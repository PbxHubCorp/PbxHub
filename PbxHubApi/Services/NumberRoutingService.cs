using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHub.Shared;
using PbxHub.Shared.Extensions;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Common.Constants;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Common.SharedModels;
using PbxHubApi.Common.UserModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;
using Serilog;
using PbxHubApi.Filters;

namespace PbxHubApi.Services
{
    public interface INumberRoutingService
    {
        Task<(List<NumberRoute>, int)> GetNumberRoutesByClientId(int clientId, int pageNumber, int pageSize, string searchText);

        Task<Response<PagedList<PhoneNumberDto>>> GetEligibleDefaultNumberRoutePhoneNumbers(int clientId,
            ListParameters listParameters);

        Task<Response<PagedList<PhoneNumberDto>>> GetEligibleCallerIdNumberRoutePhoneNumbers(int clientId,
            ListParameters listParameters, long callerId);
        Task<NumberRoute> CreateNumberRoute(int clientId, NumberRoute nr);
        Task<NumberRoute> GetNumberRouteById(int routeId);
        Task<NumberRoute> UpdateNumberRoute(int numberRouteId, NumberRoute nr);
        Task<bool> DeleteNumberRoute(int routeId);
        Task<bool> NumberRouteExistsById(int routeId);
        Task<bool> NumberRouteExistsByNumberAndCallerId(long phoneNumber, long? callerId);
        Task<(List<PhoneNumberDto>, int)> GetPhoneNumbersByClientId(int clientId, int pageNumber, int pageSize, string searchText);
        Task<(List<UserLite>, int)> GetFirstUsersByClientId(int clientid, int pageNumber, int pageSize, string searchText);
        Task<int> GetFirstUsersCount(int clientId, string searchText);
        Task<Response> BulkAssignCallerIdPoolId(int clientId, int callerIdPoolId, List<int> numberRouteIds);
        Task<Response> BulkAssignCallFlow(int clientId, int callFlowId, List<int> numberRouteIds);
        Task<Response> CreateNumberRoutes(int clientId, BulkCreateNumberRoute bulkCreateNumberRoute);
        Task<Response<List<PhoneNumberDto>>> GetAssignedNumbers(Guid UserKey);
        Task<Response<List<PhoneNumberDto>>> GetAvailableNumbers(int clientId, SearchFilter filter);
        /// <summary>
        /// This is only for CKS to support the legacy way they used to do this
        /// </summary>
        /// <param name="customRoute"></param>
        /// <returns></returns>
        Task<Response<bool>> CreateRouteCustom(CustomRoute customRoute);
    }

    public class NumberRoutingService : INumberRoutingService
    {
        private readonly SCdynePBXContext _context;
        private readonly ICallerIdPoolService _cips;
        private readonly ILogger _logger;
        private static int SystemClient => 1;

        public NumberRoutingService(SCdynePBXContext context, ICallerIdPoolService cips, ILogger logger)
        {
            _context = context;
            _cips = cips;
            _logger = logger.ForContext<NumberRoutingService>();
        }

        public async Task<(List<NumberRoute>, int)> GetNumberRoutesByClientId(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var ret = new List<NumberRoute>();
            var nps = await _context.NumberPools
                .AsNoTracking()
                .Where(
                    x => x.ClientId == clientId &&
                    (string.IsNullOrEmpty(searchText) || x.PhoneNumber.ToString().ToLower().Contains(searchText.ToLower())))
                .ToListAsync();

            int totalCount = nps.Count;

            if (pageSize > 0)
            {
                nps = nps
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            foreach (var x in nps)
            {
                ret.Add(await ToNumberRoute(x));
            }
            return (ret, totalCount);
        }

        public async Task<NumberRoute> CreateNumberRoute(int clientId, NumberRoute nr) //TODO : Make this Match EDIT better
        {
            try
            {
                var toadd = new NumberPool();
                if (nr.UserFirst == null && nr.Destination != null)
                {
                    toadd.PhoneNumber = nr.PhoneNumber; //TODO: make sure we can clean this and reject the request if not. We can add the clean number method to the utility service and reject it at the controller level 
                    toadd.CallerId = nr.CallerId != default ? nr.CallerId : default;
                    toadd.ClientId = clientId;
                    toadd.Description = !string.IsNullOrEmpty(nr.Description) ? nr.Description.Trim().Length > 20 ? nr.Description.Substring(0, 20) : nr.Description : default;
                    toadd.AssignDate = DateTime.UtcNow;
                    if (nr.CallerIdPool != default)
                    {
                        toadd.NumberPoolNameId = nr.CallerIdPool.PoolId;
                    }

                    switch ((DestinationTypes)nr.Destination.Type.id)
                    {
                        case DestinationTypes.Unassigned:
                            // nothing to assign just add what we have
                            break;
                        case DestinationTypes.AutoAttendant:
                            var dp = await _context.DialPlans
                                .Where(x => x.DialPlanId == nr.Destination.id)
                                .FirstOrDefaultAsync();

                            if (dp != null && dp.Type == (int)DestinationTypes.AutoAttendant)
                            {
                                toadd.DialPlanId = nr.Destination.id;
                            }
                            break;
                        case DestinationTypes.CallFlow:
                            var cf = await _context.DialPlans
                                .Where(x => x.DialPlanId == nr.Destination.id)
                                .FirstOrDefaultAsync();

                            if (cf != null && cf.Type == (int)DestinationTypes.CallFlow)
                            {
                                toadd.DialPlanId = nr.Destination.id;
                            }
                            break;
                        case DestinationTypes.User:
                            var user = await _context.PhoneUsers
                                .Where(x => x.UserId == nr.Destination.id)
                                .FirstOrDefaultAsync();

                            if (user != null)
                            {
                                toadd.UserId = nr.Destination.id;
                            }
                            break;
                        default:
                            //ADDLOG
                            break;
                    }
                    await _context.NumberPools.AddAsync(toadd);
                }
                else if (nr.UserFirst != null && nr.UserFirst.id != 0)
                {
                    var user = await _context.PhoneUsers
                        .FindAsync(nr.UserFirst.id); // check if user is real 

                    var dialplan = await _context.DialPlans
                        .Where(x => x.DialPlanId == nr.Destination.id && x.Type == nr.Destination.Type.id)
                        .FirstOrDefaultAsync(); // check if dial plan is real

                    toadd.PhoneNumber = nr.PhoneNumber; //TODO: make sure we can clean this and reject the request if not. We can add the clean number method to the utility service and reject it at the controller level 
                    toadd.CallerId = nr.CallerId != default ? nr.CallerId : default;
                    toadd.Description = !string.IsNullOrEmpty(nr.Description) ? nr.Description.Trim().Length > 20 ? nr.Description.Substring(0, 20) : nr.Description : default;
                    toadd.ClientId = clientId;
                    toadd.DialPlanId = 96;
                    toadd.UserId = user.UserId;
                    toadd.AssignDate = DateTime.UtcNow;
                    if (nr.CallerIdPool != default)
                    {
                        toadd.NumberPoolNameId = nr.CallerIdPool.PoolId;
                    }

                    //A user cant have 2 user first entry's with different destinations unless we decide to append the string with dial plan id or something, Its not a huge issue but we need to check for an existing one here first...  also changing one will change them all
                    var uservartoadd = await _context.UserVariables
                        .Where(x => x.UserId == nr.UserFirst.id && x.VariableName == "userfirstdestination")
                        .FirstOrDefaultAsync();

                    if (uservartoadd == null)
                    {
                        uservartoadd = new UserVariable();
                        uservartoadd.UserId = nr.UserFirst.id;
                        uservartoadd.VariableName = "userfirstdestination"; //MAYBEDO : Move to a settings file ? 
                        uservartoadd.VariableValue = dialplan.DialPlanKey.ToString();
                        await _context.UserVariables.AddAsync(uservartoadd);
                    }
                    else
                    {
                        uservartoadd.VariableValue = dialplan.DialPlanKey.ToString();
                        _context.Entry(uservartoadd).State = EntityState.Modified;
                    }
                    await _context.NumberPools.AddAsync(toadd);
                }
                else
                {
                    toadd.PhoneNumber = nr.PhoneNumber;
                    toadd.ClientId = clientId;
                    toadd.CallerId = nr.CallerId != default ? nr.CallerId : default;
                    toadd.Description = !string.IsNullOrEmpty(nr.Description) ? nr.Description.Trim().Length > 20 ? nr.Description.Substring(0, 20) : nr.Description : default;
                    if (nr.CallerIdPool != default)
                    {
                        toadd.NumberPoolNameId = nr.CallerIdPool.PoolId;
                    }
                    await _context.NumberPools.AddAsync(toadd);
                }

                await _context.SaveChangesAsync();

                return await GetNumberRouteById(toadd.NumberPoolId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<NumberRoute> GetNumberRouteById(int routeId)
        {
            var np = await _context.NumberPools
                .AsNoTracking()
                .Where(x => x.NumberPoolId == routeId)
                .FirstOrDefaultAsync();

            if (np == null)
            {
                return null;
            }

            return await ToNumberRoute(np);
        }

        public async Task<NumberRoute> UpdateNumberRoute(int numberRouteId, NumberRoute nr)
        {
            try
            {
                var toedit = await _context.NumberPools
                    .FindAsync(numberRouteId);

                if (toedit == null)
                {
                    return null;
                }

                if (nr.CallerIdPool != null)
                {
                    var calleridpool = await _context.NumberPoolNames
                        .Where(x => x.ClientId == nr.ClientId && x.NumberPoolNameId == nr.CallerIdPool.PoolId)
                        .FirstOrDefaultAsync();

                    if (calleridpool != null)
                    {
                        toedit.NumberPoolNameId = nr.CallerIdPool.PoolId;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    toedit.NumberPoolNameId = default;
                }

                toedit.PhoneNumber = nr.PhoneNumber; //TODO: make sure we can clean this and reject the request if not. We can add the clean number method to the utility service and reject it at the controller level 
                toedit.CallerId = nr.CallerId != default ? nr.CallerId : default;
                toedit.Description = !string.IsNullOrEmpty(nr.Description) ? nr.Description.Trim().Length > 20 ? nr.Description.Substring(0, 20) : nr.Description : default;
                toedit.AssignDate = DateTime.UtcNow;

                if (nr.UserFirst == null && nr.Destination != null)
                {
                    if (toedit.UserId != null)
                    {
                        toedit.UserId = default;
                    }

                    if (toedit.DialPlanId != nr.Destination.id)
                    {
                        switch ((DestinationTypes)nr.Destination.Type.id)
                        {
                            case DestinationTypes.Unassigned:
                                toedit.DialPlanId = default;
                                toedit.UserId = default;
                                break;
                            case DestinationTypes.AutoAttendant:
                                var dp = await _context.DialPlans
                                    .Where(x => x.DialPlanId == nr.Destination.id)
                                    .FirstOrDefaultAsync();

                                if (dp != null && dp.Type == (int)DestinationTypes.AutoAttendant)
                                {
                                    toedit.DialPlanId = nr.Destination.id;
                                }
                                else
                                {
                                    return null;
                                }
                                break;
                            case DestinationTypes.CallFlow:
                                var cf = await _context.DialPlans
                                    .Where(x => x.DialPlanId == nr.Destination.id)
                                    .FirstOrDefaultAsync();

                                if (cf != null && cf.Type == (int)DestinationTypes.CallFlow)
                                {
                                    toedit.DialPlanId = nr.Destination.id;
                                }
                                else
                                {
                                    return null;
                                }
                                break;
                            case DestinationTypes.User:
                                if (toedit.DialPlanId != null)
                                {
                                    toedit.DialPlanId = default;
                                }
                                var user = await _context.PhoneUsers
                                    .Where(x => x.UserId == nr.Destination.id)
                                    .FirstOrDefaultAsync();

                                if (user != null)
                                {
                                    toedit.UserId = nr.Destination.id;
                                }
                                else
                                {
                                    return null;
                                }
                                break;
                            default:
                                //ADDLOG
                                break;
                        }
                        _context.Entry(toedit).State = EntityState.Modified;
                    }
                }
                else if (nr.UserFirst != default && nr.UserFirst.id != 0 && nr.Destination != default)
                {
                    if (toedit.UserId != nr.UserFirst.id)
                    {
                        var user = await _context.PhoneUsers.FindAsync(nr.UserFirst.id);
                        if (user != null && user.ClientId == nr.ClientId)
                        {
                            toedit.UserId = user.UserId;
                        }
                        else
                        {
                            return null;
                        }
                    }

                    var dialplan = await _context.DialPlans
                        .Where(x => x.DialPlanId == nr.Destination.id && x.Type == nr.Destination.Type.id)
                        .FirstOrDefaultAsync();

                    if (dialplan != null && dialplan.ClientId == nr.ClientId)
                    {
                        toedit.DialPlanId = nr.Destination.id;
                    }
                    else
                    {
                        return null;
                    }

                    var uservartoadd = await _context.UserVariables
                        .Where(x => x.UserId == nr.UserFirst.id && x.VariableName == "userfirstdestination")
                        .FirstOrDefaultAsync();

                    if (uservartoadd == null)
                    {
                        uservartoadd = new UserVariable();
                        uservartoadd.UserId = nr.UserFirst.id;
                        uservartoadd.VariableName = "userfirstdestination"; //MAYBEDO : Move to a settings file ? 
                        uservartoadd.VariableValue = dialplan.DialPlanKey.ToString();
                        await _context.UserVariables.AddAsync(uservartoadd);
                    }
                    else
                    {
                        uservartoadd.VariableValue = dialplan.DialPlanKey.ToString();
                        _context.Entry(uservartoadd).State = EntityState.Modified;
                    }

                    var userfirstdialplan = await _context.DialPlans
                        .AsNoTracking()
                        .Where(x => x.DialPlanKey == Guid.Parse("D859D98D-7CD3-4516-ABF7-EFD02433442D"))
                        .FirstOrDefaultAsync();

                    if (userfirstdialplan == null)
                    {
                        return null;
                    }

                    if (userfirstdialplan.Type != (int)DialplanType.System)
                    {
                        return null;
                    }

                    toedit.DialPlanId = userfirstdialplan.DialPlanId;
                    _context.Entry(toedit).State = EntityState.Modified;
                }
                else
                {
                    _context.Entry(toedit).State = EntityState.Modified;
                }

                await _context.SaveChangesAsync();

                return await GetNumberRouteById(toedit.NumberPoolId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<bool> DeleteNumberRoute(int routeId)
        {
            try
            {
                var numberPool = await _context.NumberPools.FindAsync(routeId);
                if (numberPool == null)
                {
                    return false;
                }

                _context.NumberPools.Remove(numberPool);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task<bool> NumberRouteExistsById(int id)
        {
            return await _context.NumberPools
                .AnyAsync(x => x.NumberPoolId == id);
        }

        public async Task<bool> NumberRouteExistsByNumberAndCallerId(long phoneNumber, long? callerId)
        {
            try
            {
                if (callerId == default)
                {
                    return await _context.NumberPools
                        .AnyAsync(x => x.PhoneNumber == phoneNumber);
                }
                else
                {
                    return await _context.NumberPools
                        .AnyAsync(x => (x.PhoneNumber == phoneNumber && x.CallerId == callerId));
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<(List<PhoneNumberDto>, int)> GetPhoneNumbersByClientId(int clientId, int pageNumber, int pageSize, string searchText)
        {
            List<PhoneNumberDto> ret = new List<PhoneNumberDto>();

            var phoneNumbers = await _context.PhoneNumbers
                .AsNoTracking()
                .Where(
                    x => x.ClientId == clientId &&
                    (string.IsNullOrEmpty(searchText) || x.PhoneNumber1.ToString().ToLower().Contains(searchText.ToLower())))
                .ToListAsync();

            int totalCount = phoneNumbers.Count;

            if (phoneNumbers.Count < 1)
            {
                phoneNumbers = await _context.PhoneNumbers
                    .AsNoTracking()
                    .Where(x => x.ClientId == 1 &&
                        (string.IsNullOrEmpty(searchText) || x.PhoneNumber1.ToString().ToLower().Contains(searchText.ToLower())))
                    .ToListAsync();

                foreach (var x in phoneNumbers)
                {
                    x.ClientId = clientId;
                }
            }

            if (pageSize > 0)
            {
                phoneNumbers = phoneNumbers
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            foreach (var p in phoneNumbers)
            {
                ret.Add(PhoneNumberDto.ToDto(p));
            }

            return (ret, totalCount);
        }

        public async Task<Response<PagedList<PhoneNumberDto>>> GetEligibleDefaultNumberRoutePhoneNumbers(int clientId, ListParameters listParameters)
        {
            try
            {
                var phoneNumbers = await _context.PhoneNumbers
                    .AsNoTracking()
                    .Where(
                        pn => pn.ClientId == clientId &&
                              pn.Archive == false &&
                              (string.IsNullOrEmpty(listParameters.SearchText) ||
                               EF.Functions.Like(pn.PhoneNumber1.ToString(), $"%{listParameters.SearchText}%")) &&
                              (!_context.NumberPools.AsNoTracking()
                                  .Any(np => np.ClientId == clientId &&
                                             np.PhoneNumber == pn.PhoneNumber1 &&
                                             np.CallerId == null))
                    ).ToListAsync();

                int totalCount = phoneNumbers.Count;

                if (phoneNumbers.Count < 1)
                {
                    phoneNumbers = await _context.PhoneNumbers
                        .AsNoTracking()
                        .Where(x => x.ClientId == SystemClient &&
                                    (string.IsNullOrEmpty(listParameters.SearchText) ||
                                     EF.Functions.Like(x.PhoneNumber1.ToString(), $"%{listParameters.SearchText}")) &&
                                    (!_context.NumberPools.AsNoTracking()
                                        .Any(np => np.ClientId == clientId &&
                                                   np.PhoneNumber == x.PhoneNumber1 &&
                                                   np.CallerId == null))
                        ).ToListAsync();

                    phoneNumbers.ForEach(x => x.ClientId = clientId);
                }

                var phoneNumberDtos = new List<PhoneNumberDto>();
                phoneNumbers
                    .SlicePage(listParameters)
                    .ForEach(pn => phoneNumberDtos.Add(PhoneNumberDto.ToDto(pn)));

                return Response<PagedList<PhoneNumberDto>>.Success(new PagedList<PhoneNumberDto>()
                { Items = phoneNumberDtos, TotalItems = totalCount });
            }
            catch (Exception e)
            {
                const string error = "Failed to get phone numbers!";
                _logger.Error(e, error);
                return Response<PagedList<PhoneNumberDto>>.Failed(error);
            }
        }

        public async Task<Response<PagedList<PhoneNumberDto>>> GetEligibleCallerIdNumberRoutePhoneNumbers(int clientId, ListParameters listParameters, long callerId)
        {
            try
            {
                // Ensure that a default route exists. Default defined by a route callerid is null for that phone#)
                // NumberRoute cannot exist with same callerId for phone number
                var phoneNumbers = await _context.PhoneNumbers
                    .AsNoTracking()
                    .Where(
                        pn => pn.ClientId == clientId &&
                              pn.Archive == false &&
                              (string.IsNullOrEmpty(listParameters.SearchText) ||
                               EF.Functions.Like(pn.PhoneNumber1.ToString(), $"%{listParameters.SearchText}%"))
                              && (_context.NumberPools.AsNoTracking() //Exists
                                  .Any(np => np.ClientId == clientId &&
                                             np.PhoneNumber == pn.PhoneNumber1 &&
                                             np.CallerId == null))
                              && (!_context.NumberPools.AsNoTracking() //Not Exists
                                  .Any(np => np.ClientId == clientId &&
                                             np.PhoneNumber == pn.PhoneNumber1 &&
                                             np.CallerId == callerId))
                    ).ToListAsync();

                int totalCount = phoneNumbers.Count;

                if (phoneNumbers.Count < 1)
                {
                    phoneNumbers = await _context.PhoneNumbers
                        .AsNoTracking()
                        .Where(x => x.ClientId == SystemClient &&
                                    (string.IsNullOrEmpty(listParameters.SearchText) ||
                                     EF.Functions.Like(x.PhoneNumber1.ToString(), $"%{listParameters.SearchText}")) &&
                                   (_context.NumberPools.AsNoTracking() //Exists
                                       .Any(np => np.ClientId == clientId &&
                                                  np.PhoneNumber == x.PhoneNumber1 &&
                                                  np.CallerId == null))
                                   && (!_context.NumberPools.AsNoTracking() //Not Exists
                                       .Any(np => np.ClientId == clientId &&
                                                  np.PhoneNumber == x.PhoneNumber1 &&
                                                  np.CallerId == callerId))
                        ).ToListAsync();

                    phoneNumbers.ForEach(x => x.ClientId = clientId);
                }

                var phoneNumberDtos = new List<PhoneNumberDto>();
                phoneNumbers
                    .SlicePage(listParameters)
                    .ForEach(pn => phoneNumberDtos.Add(PhoneNumberDto.ToDto(pn)));

                return Response<PagedList<PhoneNumberDto>>.Success(new PagedList<PhoneNumberDto>()
                { Items = phoneNumberDtos, TotalItems = totalCount });
            }
            catch (Exception e)
            {
                const string error = "Failed to get phone numbers!";
                _logger.Error(e, error);
                return Response<PagedList<PhoneNumberDto>>.Failed(error);
            }
        }


        public async Task<(List<UserLite>, int)> GetFirstUsersByClientId(int clientid, int pageNumber, int pageSize, string searchText)
        {
            var firstUsers = new List<UserLite>();


            var phoneUsers = await _context.PhoneUsers
                .Where(x => x.ClientId == clientid && x.Archive == false)
                .ToListAsync();

            foreach (var user in phoneUsers)
            {
                var ret = UserLite.ToDto(user);
                firstUsers.Add(ret);
            }



            firstUsers = firstUsers
                .FindAll(x => (string.IsNullOrEmpty(searchText) || x.FirstName.ToLower().Contains(searchText.ToLower()) || x.LastName.ToLower().Contains(searchText.ToLower())));

            int totalCount = firstUsers.Count;

            if (pageSize > 0)
            {
                firstUsers = firstUsers
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            return (firstUsers, totalCount);
        }

        public async Task<int> GetFirstUsersCount(int clientId, string searchText)
        {
            var firstUsers = new List<UserLite>();

            var userVariables = await _context.UserVariables
                .Where(x => x.VariableName == "userfirstdestination")
                .ToListAsync();

            foreach (var x in userVariables)
            {
                var phoneUser = await _context.PhoneUsers.FindAsync(x.UserId);
                var ret = UserLite.ToDto(phoneUser);
                firstUsers.Add(ret);
            }

            firstUsers = firstUsers
                .FindAll(x => (string.IsNullOrEmpty(searchText) || x.FirstName.ToLower().Contains(searchText.ToLower()) || x.LastName.ToLower().Contains(searchText.ToLower())));

            return firstUsers.Count;
        }

        private async Task<NumberRoute> ToNumberRoute(NumberPool np)
        {
            return await Task.Run(async () =>
            {
                var x = new NumberRoute();
                x.NumberRouteId = np.NumberPoolId;
                x.PhoneNumber = np.PhoneNumber;
                x.CallerId = np.CallerId;
                x.Description = np.Description != default ? np.Description : "Notes";
                if (np.NumberPoolNameId != default)
                {
                    x.CallerIdPool = await _cips.GetCallerIdPoolById((int)np.NumberPoolNameId);
                }

                if (np.DialPlanId != default && np.UserId != default)
                {
                    var user = _context.PhoneUsers
                        .Where(x => x.UserId == np.UserId)
                        .FirstOrDefault();

                    if (user != default)
                    {
                        x.UserFirst.id = user.UserId;
                        x.UserFirst.FirstName = user.FirstName;
                        x.UserFirst.LastName = user.LastName;
                    }

                    var dialplan = await _context.DialPlans.FindAsync(np.DialPlanId);
                    if (dialplan?.Type == (int)DialplanType.System && dialplan.DialPlanKey == Guid.Parse("D859D98D-7CD3-4516-ABF7-EFD02433442D"))
                    {
                        x.Destination = await GetUserFirstDestination(user.UserId);
                    }
                }
                else if (np.DialPlanId != default)
                {
                    var dialplan = await _context.DialPlans.FindAsync(np.DialPlanId);
                    if (dialplan?.Type != default)
                    {
                        x.Destination = await GetDestination((int)np.DialPlanId);
                    }
                }
                else if (np.UserId != default)
                {
                    x.Destination = await GetUserOnlyDestination(np.UserId);
                }
                else
                {
                    x.Destination = new Destination();
                    x.Destination.Type = new DestinationType(DestinationTypes.Unassigned);
                    x.Destination.Name = DestinationTypes.Unassigned.ToString();
                }
                x.ClientId = np.ClientId;
                return x;
            });
        }

        public async Task<Response> BulkAssignCallerIdPoolId(int clientId, int callerIdPoolId, List<int> numberRouteIds)
        {
            try
            {
                var numRoutesForEdit = await _context.NumberPools
                    .Where(x => x.ClientId.HasValue && x.ClientId.Value == clientId
                                                    && numberRouteIds.Contains(x.NumberPoolId))
                    .ToListAsync();

                if (numRoutesForEdit == null || !numRoutesForEdit.Any())
                {
                    return Response.Failed("Number Routes not found!");
                }

                //verify poolId - throws ex if not found
                var poolNameId = await _context.NumberPoolNames
                    .Where(x => x.ClientId == clientId &&
                                x.NumberPoolNameId == callerIdPoolId)
                    .FirstAsync();

                numRoutesForEdit
                    .Where(x => x.NumberPoolNameId != poolNameId.NumberPoolNameId).ToList()
                    .ForEach(x => x.NumberPoolNameId = poolNameId.NumberPoolNameId);

                await _context.SaveChangesAsync();
                return Response.Success($"{numberRouteIds.Count} Number Routes updated successfully!");
            }
            catch (Exception e)
            {
                _logger.Error(e, "Failed to bulk assign callerIdPoolId {PoolId} to Number Routes for clientId: {ClientId}", callerIdPoolId, clientId);
                return Response.Failed("Failed to bulk assign CallerId PoolId to Number Routes");
            }
        }

        public async Task<Response> BulkAssignCallFlow(int clientId, int callFlowId, List<int> numberRouteIds)
        {
            try
            {
                var numRoutesForEdit = await _context.NumberPools
                    .Where(x => x.ClientId.HasValue && x.ClientId.Value == clientId && numberRouteIds.Contains(x.NumberPoolId))
                    .ToListAsync();

                if (numRoutesForEdit == null || !numRoutesForEdit.Any())
                {
                    return Response.Failed("Number Routes not found!");
                }

                // make sure valid callflow
                var callFlowDialPlanId = await _context.DialPlans
                    .FirstAsync(x => x.DialPlanId == callFlowId
                                     && x.ClientId == clientId
                                     && (x.Type ?? -1) == (int)DestinationTypes.CallFlow);

                // only update those with different - dont update with same value
                numRoutesForEdit
                    .Where(x => x.DialPlanId != callFlowDialPlanId.DialPlanId).ToList()
                    .ForEach(x =>
                    {
                        x.DialPlanId = callFlowDialPlanId.DialPlanId;

                        if (x.UserId is > 0) // clear user if assigned
                        {
                            x.UserId = null;
                        }
                    });

                await _context.SaveChangesAsync();

                return Response.Success($"{numRoutesForEdit.Count} Number Routes updated successfully!");
            }
            catch (Exception e)
            {
                _logger.Error(e, "Failed to bulk assign call flow Id {CallFlowId} to Number Routes for clientId: {ClientId}", callFlowId, clientId);
                return Response.Failed("Failed to bulk assign Call Flow to selected Number Routes");
            }
        }

        public async Task<Response> CreateNumberRoutes(int clientId, BulkCreateNumberRoute bulkCreateNumberRoute)
        {
            try
            {
                _logger.Debug("Creating multiple number routes from model number route: {@BulkNumberRoute}", bulkCreateNumberRoute);

                bulkCreateNumberRoute.ClientId ??= clientId;

                var validationResponse = await ValidateNumberRoutes(bulkCreateNumberRoute);
                if (!validationResponse.Succeeded)
                {
                    _logger.Error("BulkCreateNumberRoute model phone numbers failed validation for CreateNumberRoutes");
                    return validationResponse;
                }

                if (bulkCreateNumberRoute.UserFirst?.id == 0)
                {
                    bulkCreateNumberRoute.UserFirst = null;
                }

                if (bulkCreateNumberRoute.Destination?.id == 0)
                {
                    bulkCreateNumberRoute.Destination = null;
                }

                if (bulkCreateNumberRoute.CallerIdPool?.PoolId == 0)
                {
                    bulkCreateNumberRoute.CallerIdPool = null;
                }

                string getDescription() => !string.IsNullOrEmpty(bulkCreateNumberRoute.Description)
                    ? bulkCreateNumberRoute.Description.Trim().WithMaxLength(20)
                    : default;

                int? getNumberPoolNameId() => bulkCreateNumberRoute.CallerIdPool != default
                    ? bulkCreateNumberRoute.CallerIdPool.PoolId
                    : null;

                if (bulkCreateNumberRoute.UserFirst == null && bulkCreateNumberRoute.Destination != null)
                {
                    var destinationType = bulkCreateNumberRoute.Destination.Type.id;
                    int? dialPlanId = null;
                    int? userId = null;

                    switch ((DestinationTypes)destinationType)
                    {
                        case DestinationTypes.AutoAttendant:
                        case DestinationTypes.CallFlow:
                            var dp = await _context.DialPlans
                                .AsNoTracking()
                                .Where(x => x.DialPlanId == bulkCreateNumberRoute.Destination.id)
                                .FirstOrDefaultAsync();

                            if (dp?.Type == destinationType)
                            {
                                dialPlanId = bulkCreateNumberRoute.Destination.id;
                            }

                            break;
                        case DestinationTypes.User:
                            var user = await _context.PhoneUsers
                                .AsNoTracking()
                                .Where(x => x.UserId == bulkCreateNumberRoute.Destination.id)
                                .FirstOrDefaultAsync();

                            if (user != null)
                            {
                                userId = bulkCreateNumberRoute.Destination.id;
                            }

                            break;
                        default:
                            var error = "Invalid Destination Type";
                            _logger.Error("{Error} {DestinationType}", error, destinationType);
                            return Response.Failed(error);
                    }

                    var numberPoolsToAdd = bulkCreateNumberRoute.PhoneNumbers
                        .Select(number => new NumberPool()
                        {
                            AssignDate = DateTime.UtcNow,
                            ClientId = clientId,
                            CallerId = bulkCreateNumberRoute.CallerId,
                            Description = getDescription(),
                            DialPlanId = dialPlanId,
                            NumberPoolNameId = getNumberPoolNameId(),
                            PhoneNumber = number,
                            UserId = userId,
                        });

                    await _context.NumberPools.AddRangeAsync(numberPoolsToAdd);
                }
                else if (bulkCreateNumberRoute.UserFirst != null && bulkCreateNumberRoute.UserFirst.id != 0)
                {
                    var user = await _context.PhoneUsers
                        .FindAsync(bulkCreateNumberRoute.UserFirst.id); // check if user is real 

                    var dialplan = await _context.DialPlans
                        .Where(x => x.DialPlanId == bulkCreateNumberRoute.Destination.id &&
                                    x.Type == bulkCreateNumberRoute.Destination.Type.id)
                        .FirstOrDefaultAsync(); // check if dial plan is real

                    if (dialplan == null)
                    {
                        _logger.Error("Dialplan not found for DestinationId: {DestinationId}", bulkCreateNumberRoute.Destination?.id);
                        return Response.Failed("Dialplan not found!");
                    }

                    //A user cant have 2 user first entry's with different destinations unless we decide to append the string with dial plan id or something,
                    //Its not a huge issue but we need to check for an existing one here first...
                    //also changing one will change them all
                    const string userFirstDestination = "userfirstdestination";
                    var uservartoadd = await _context.UserVariables
                        .Where(x => x.UserId == bulkCreateNumberRoute.UserFirst.id && x.VariableName == userFirstDestination)
                        .FirstOrDefaultAsync();

                    if (uservartoadd == null)
                    {
                        var newUserVar = new UserVariable
                        {
                            UserId = bulkCreateNumberRoute.UserFirst.id,
                            VariableName = userFirstDestination, //MAYBEDO : Move to a settings file ? 
                            VariableValue = dialplan.DialPlanKey.ToString()
                        };
                        await _context.UserVariables.AddAsync(newUserVar);
                    }
                    else
                    {
                        uservartoadd.VariableValue = dialplan.DialPlanKey.ToString();
                        _context.Entry(uservartoadd).State = EntityState.Modified;
                    }

                    var numberPoolsToAdd = bulkCreateNumberRoute.PhoneNumbers
                        .Select(number => new NumberPool
                        {
                            AssignDate = DateTime.UtcNow,
                            ClientId = clientId,
                            CallerId = bulkCreateNumberRoute.CallerId,
                            Description = getDescription(),
                            DialPlanId = 96,
                            NumberPoolNameId = getNumberPoolNameId(),
                            PhoneNumber = number,
                            UserId = user.UserId
                        });

                    await _context.NumberPools.AddRangeAsync(numberPoolsToAdd);
                }
                else
                {
                    var numberPoolsToAdd = bulkCreateNumberRoute.PhoneNumbers
                        .Select(number => new NumberPool
                        {
                            ClientId = clientId,
                            CallerId = bulkCreateNumberRoute.CallerId,
                            Description = getDescription(),
                            PhoneNumber = number,
                            NumberPoolNameId = getNumberPoolNameId()
                        });

                    await _context.NumberPools.AddRangeAsync(numberPoolsToAdd);
                }

                await _context.SaveChangesAsync();

                return Response.Success("Number Routes saved successfully!");
            }
            catch (Exception e)
            {
                const string error = "Failed to save number routes!";
                _logger.Error(e, error);
                return Response.Failed(error);
            }
        }

        private async Task<Destination> GetUserOnlyDestination(int? userId)
        {
            var d = new Destination();
            var pu = await _context.PhoneUsers.FindAsync(userId);
            if (pu != null)
            {
                d.id = pu.UserId;
                d.Name = $"{pu.FirstName} {pu.LastName}";
                d.Type = new DestinationType(DestinationTypes.User);
            }
            return d;
        }

        private async Task<Destination> GetUserFirstDestination(int userId)
        {
            var d = new Destination();
            var uservar = await _context.UserVariables
                .AsNoTracking()
                .Where(x => x.UserId == userId && x.VariableName == "userfirstdestination")
                .Select(x => x.VariableValue)
                .FirstOrDefaultAsync();

            if (Guid.TryParse(uservar, out Guid result))
            {
                var dp = await _context.DialPlans
                    .AsNoTracking()
                    .Where(x => x.DialPlanKey == result)
                    .FirstOrDefaultAsync();

                d.id = dp.DialPlanId;
                d.Name = dp.PlanName;
                d.Type = (DestinationTypes)dp.Type switch
                {
                    DestinationTypes.Queue => new DestinationType(DestinationTypes.Legacy),
                    _ => new DestinationType((DestinationTypes)dp.Type),
                };
            }
            return d;
        }

        private async Task<Destination> GetDestination(int id)
        {
            var d = new Destination();
            var dp = await _context.DialPlans
                .AsNoTracking()
                .Where(x => x.DialPlanId == id)
                .FirstOrDefaultAsync();

            d.id = dp.DialPlanId;
            d.Name = dp.PlanName;
            d.Type = (DestinationTypes)dp.Type switch
            {
                DestinationTypes.Queue => new DestinationType(DestinationTypes.Legacy),
                _ => new DestinationType((DestinationTypes)dp.Type),
            };

            return d;
        }


        /// <summary>
        /// Validate for backend to ensure number routes follow rules
        /// Only one default route allowed per phone number
        /// CallerId : PhoneNumber is unique
        /// CallerId : PhoneNumber route requires predicate of existing default route
        /// </summary>
        /// <param name="bulkCreateNumberRoute"></param>
        /// <returns></returns>
        private async Task<Response> ValidateNumberRoutes(BulkCreateNumberRoute bulkCreateNumberRoute)
        {
            var modelValidator = new BulkCreateNumberRouteValidator();
            var validation = await modelValidator.ValidateAsync(bulkCreateNumberRoute);
            if (!validation.IsValid)
            {
                return Response.Failed($"Unable to complete request. {validation.ToString()}");
            }

            if (!bulkCreateNumberRoute.ClientId.HasValue) return Response.Failed("Unable to complete request. The ClientId was not provided.");

            var clientId = bulkCreateNumberRoute.ClientId.Value;
            var listParameters = ListParameters.Indeterminate();

            //check if it is a default route
            if (!bulkCreateNumberRoute.CallerId.HasValue)
            {
                var defaultNumberResponse = await GetEligibleDefaultNumberRoutePhoneNumbers(clientId, listParameters);
                return !defaultNumberResponse.Succeeded
                    ? defaultNumberResponse
                    : CompareNumbersEligibility(bulkCreateNumberRoute.PhoneNumbers, defaultNumberResponse.Data.Items,
                        failMessage: "Phone numbers already exist with default number routes.");
            }

            //it is a callerId route
            var callerIdNumberResponse = await GetEligibleCallerIdNumberRoutePhoneNumbers(clientId, listParameters,
                bulkCreateNumberRoute.CallerId.Value);

            return !callerIdNumberResponse.Succeeded
                ? callerIdNumberResponse
                : CompareNumbersEligibility(bulkCreateNumberRoute.PhoneNumbers, callerIdNumberResponse.Data.Items,
                    failMessage: "Number routes must have a default route and only one can exist with the same CallerId.");

            //local
            Response CompareNumbersEligibility(List<long> phoneNumbers,
                List<PhoneNumberDto> eligiblePhoneNumbers, string failMessage)
            {
                //get any phonenumbers that exist in the model's phonenumbers that do not exist in what's eligible
                var prohibited = phoneNumbers
                    .Where(numberForCompare =>
                        !eligiblePhoneNumbers.Select(x => x.PhoneNumber1).Contains(numberForCompare))
                    .ToList();

                if (prohibited.Any())
                {
                    var invalidNumberString = string.Join($",{Environment.NewLine}", prohibited);
                    var message = $"{failMessage} The following phone numbers are invalid: {Environment.NewLine}{invalidNumberString}";
                    _logger.Debug(message);
                    return Response.Failed(message);
                }

                return Response.Success();
            }
        }

        public async Task<Response<List<PhoneNumberDto>>> GetAssignedNumbers(Guid UserKey)
        {
            var ret = new Response<List<PhoneNumberDto>>();

            var numbers = await (from a in _context.Set<NumberPool>()
                                 join b in _context.Set<PhoneUser>()
                                         .Where(x => x.UserKey == UserKey)
                                     on a.UserId equals b.UserId
                                 join c in _context.Set<PhoneNumber>()
                                 on a.PhoneNumber equals c.PhoneNumber1
                                 select PhoneNumberDto.ToDto(c)).ToListAsync();


            ret.Data = numbers;
            if (numbers.Count == 0)
            {
                ret.Message = "No Numbers Assigned to This User";
            }

            return ret;
        }

        public async Task<Response<List<PhoneNumberDto>>> GetAvailableNumbers(int clientId, SearchFilter filter)
        {
            var ret = new Response<List<PhoneNumberDto>>();
            var numbers = await (from a in _context.Set<PhoneNumber>()
                                     .Where(x => x.ClientId == clientId
                                     && !x.Archive
                                     && x.PhoneNumber1.ToString().Contains(filter.SearchText))
                                 join b in _context.Set<NumberPool>()
                                     on a.PhoneNumber1! equals b.PhoneNumber
                                 select PhoneNumberDto.ToDto(a))
                                     .ToListAsync();

            ret.Data = numbers;
            if (numbers.Count == 0)
            {
                ret.Message = "No Numbers Available";
            }

            return ret;
        }
       
        public async Task<Response<bool>> CreateRouteCustom(CustomRoute customRoute)
        {
            var ret = new Response<bool>();

            var client = await _context.Clients.AsNoTracking()
                .FirstOrDefaultAsync(x => x.LicenseKey == customRoute.ClientKey && !x.Archive);

            if (client == null || client.ClientId != 3)
            {
                ret.Data = false;
                ret.Succeeded = false;
                ret.Error = "Client Key Not Valid";
                return ret;
            }

            var user = await _context.PhoneUsers
            .FirstOrDefaultAsync(x => x.UserKey == customRoute.UserKey && x.ClientId == client.ClientId);
            
            if (user == null)
            {
                ret.Data = false;
                ret.Succeeded = false;
                ret.Error = "User Not Found";
                return ret;
            }

            var DialPlan = await _context.DialPlans
                .FirstOrDefaultAsync(x => x.DialPlanKey == customRoute.DialPlanKey);

            if (DialPlan == null)
            {
                ret.Data = false;
                ret.Succeeded = false;
                ret.Error = "Dial Plan Not Found";
                return ret;
            }

            await _context.UserVariables.AddAsync(new UserVariable()
            {
                UserId = user.UserId,
                VariableName = "userfirstdestination",
                VariableValue = customRoute.DialPlanKey.ToString()
            });

            await _context.NumberPools.AddAsync(new NumberPool()
            {
                ClientId = client.ClientId,
                PhoneNumber = customRoute.PhoneNumber.PhoneNumber1,
                UserId = user.UserId,
                DialPlanId = 96,
                Description = "WebCollex"
            });

            await _context.SaveChangesAsync();

            ret.Data = true;
            ret.Succeeded = true;
            ret.Message = "Route Created";
            return ret;
        }

    }
}
