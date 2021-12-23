using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text.Json;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Common.AutoAttendant;
using PbxHub.Common.BlockNumber;
using PbxHub.Common.CallerIdPools;
using PbxHub.Common.CallFlows;
using PbxHub.Common.Clients;
using PbxHub.Common.MonitorStorageLocations;
using PbxHub.Common.NumberRoutes;
using PbxHub.Common.PbxServers;
using PbxHub.Common.Queues;
using PbxHub.Common.Shared;
using PbxHub.Common.Sounds;
using PbxHub.Common.StaticPeers;
using PbxHub.Common.Users;
using PbxHub.Common.Auth;

namespace PbxHub.Admin.App.Services
{
    public interface IApiService
    {
        #region Client

        Task<(IEnumerable<Client>, int)> GetClients(int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<Client>> GetClients();
        Task<(IEnumerable<Client>, int)> GetClients(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<Client>> GetClients(int clientId);
        Task<(Client, string)> CreateClient(Client client);
        Task<Client> GetClient(int clientId);
        Task<(Client, string)> UpdateClient(int clientId, Client client);
        Task DeleteClient(int clientId);
        Task<(bool, string)> GetPermission(string email, string password);
        Task<(IEnumerable<AutoAttendant>, int)> GetAutoAttendants(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<AutoAttendant>> GetAutoAttendants(int clientId);
        Task<(IEnumerable<BlockNumber>, int)> GetBlockNumbers(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<BlockNumber>> GetBlockNumbers(int clientId);
        Task<(IEnumerable<CallerIdPool>, int)> GetCallerIdPools(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<CallerIdPool>> GetCallerIdPools(int clientId);
        Task<(IEnumerable<CallFlow>, int)> GetCallFlows(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<CallFlow>> GetCallFlows(int clientId);
        Task<(IEnumerable<NumberRoute>, int)> GetNumberRoutes(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<NumberRoute>> GetNumberRoutes(int clientId);
        Task<(IEnumerable<Queue>, int)> GetQueues(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<Queue>> GetQueues(int clientId);
        Task<(IEnumerable<User>, int)> GetUsers(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<User>> GetUsers(int clientId);
        Task<(IEnumerable<SoundFile>, int)> GetSoundFiles(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<User>> GetVoicemailUsers(int clientId);
        Task<IEnumerable<DestinationType>> GetDestinationTypes();
        Task<(IEnumerable<PbxTimeZone>, int)> GetTimeZones(int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<PbxTimeZone>> GetTimeZones();
        

        #endregion

        #region AutoAttendant

        Task<(AutoAttendant, string)> CreateAutoAttendant(int clientId, AutoAttendant autoAttendant);
        Task<AutoAttendant> GetAutoAttendant(int autoAttendantId);
        Task<(AutoAttendant, string)> UpdateAutoAttendant(int autoAttendantId, AutoAttendant autoAttendant);
        Task DeleteAutoAttendant(int autoAttendantId);
        Task<AutoAttendant> GetTemplateAutoAttendant(int clientId);
        Task<GreetingSound> AssignSound(int autoAttendantId, GreetingType type, SoundFile soundFile);
        Task<(IEnumerable<DigitRoute>, int)> GetDigitRoutes(int autoAttendantId, int pageNumber, int pageSize);
        Task<(IEnumerable<DigitRoute>, int)> GetTemplateDigitRoutes(int pageNumber, int pageSize);
        Task<(IEnumerable<DigitRoute>, string)> UpdateDigitRoutes(int autoAttendantId, List<DigitRoute> routes);

        #endregion

        #region User

        Task<(User, string)> CreateUser(int clientId, User user);
        Task<User> GetUser(int userId);
        Task<(User, string)> UpdateUser(int userId, User user);
        Task DeleteUser(int userId);
        Task<WebPhoneInfo> GetWebPhoneInfo(int userId);
        Task<IEnumerable<LicenseType>> GetLicenseTypes();

        #endregion

        #region Queue

        Task<(Queue, string)> CreateQueue(int clientId, Queue queue);
        Task<Queue> GetQueue(int queueId);
        Task<(Queue, string)> UpdateQueue(int queueId, Queue queue);
        Task DeleteQueue(int queueId);
        Task<IEnumerable<QueueType>> GetQueueTypes();
        Task<(IEnumerable<QueueMember>, int)> GetQueueMembers(int queueId, int pageNumber, int pageSize);
        Task<IEnumerable<QueueMember>> GetQueueMembers(int queueId);
        Task<(IEnumerable<QueueMember>, string)> AddQueueMembers(int queueId, User[] users);
        Task<IEnumerable<User>> GetEligibleQueueMembers(int queueId);
        Task<(IEnumerable<User>, int)> GetEligibleQueueMembers(int queueId, int pageNumber, int pageSize, string searchText);
        Task<(QueueMember, string)> UpdateQueueMember(int memberId, QueueMember queueMember);
        Task DeleteQueueMember(int memberId);
        Task<(IEnumerable<QueueSupervisor>, int)> GetQueueSupervisors(int queueId, int pageNumber, int pageSize);
        Task<IEnumerable<QueueSupervisor>> GetQueueSupervisors(int queueId);
        Task<(IEnumerable<QueueSupervisor>, string)> AddQueueSupervisors(int queueId, User[] users);
        Task<IEnumerable<User>> GetEligibleQueueSupervisors(int queueId);
        Task<(IEnumerable<User>, int)> GetEligibleQueueSupervisors(int queueId, int pageNumber, int pageSize, string searchText);
        Task DeleteQueueSupervisor(int supervisorId);

        #endregion

        #region CallerIdPool

        Task<(CallerIdPool, string)> CreateCallerIdPool(int clientId, CallerIdPool callerIdPool);
        Task<CallerIdPool> GetCallerIdPool(int poolId);
        Task<(CallerIdPool, string)> UpdateCallerIdPool(int poolId, CallerIdPool callerIdPool);
        Task DeleteCallerIdPool(int poolId);
        Task<IEnumerable<PoolType>> GetCallerIdPoolTypes();

        #endregion

        #region CallFlow

        Task<(CallFlow, string)> CreateCallFlow(int clientId, CallFlow callFlow);
        Task<CallFlow> GetCallFlow(int callFlowId);
        Task<(CallFlow, string)> UpdateCallFlow(int callFlowId, CallFlow callFlow);
        Task DeleteCallFlow(int callFlowId);
        Task<(CallFlow, string)> CreateExtension(int callFlowId, Extension extension);
        Task<(CallFlow, string)> UpdateExtensions(int callFlowId, List<Extension> extensions);
        Task DeleteExtension(int callFlowId, string extensionName);
        Task<(CallFlow, string)> CreateStep(int callFlowId, Step step);
        Task<(CallFlow, string)> UpdateStep(int callFlowId, Step step);
        Task DeleteStep(int callFlowId, int stepId);
        Task<CallFlow> GetTemplateCallFlow(int clientId);
        Task<IEnumerable<DestinationType>> GetCallFlowDestinationTypes();

        #endregion

        #region NumberRoute

        Task<(NumberRoute, string)> CreateNumberRoute(int clientId, NumberRoute numberRoute);
        Task<NumberRoute> GetNumberRoute(int numberRouteId);
        Task<(NumberRoute, string)> UpdateNumberRoute(int numberRouteId, NumberRoute numberRoute);
        Task DeleteNumberRoute(int numberRouteId);
        Task<(IEnumerable<PhoneNumber>, int)> GetEligiblePhoneNumbers(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<PhoneNumber>> GetEligiblePhoneNumbers(int clientId);
        Task<(IEnumerable<UserLite>, int)> GetEligibleFirstUsers(int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<UserLite>> GetEligibleFirstUsers();

        #endregion

        #region BlockNumber

        Task<(BlockNumber, string)> CreateBlockNumber(int clientId, BlockNumber blockNumber);
        Task<BlockNumber> GetBlockNumber(int blockNumberId);
        Task<(BlockNumber, string)> UpdateBlockNumber(int blockNumberId, BlockNumber blockNumber);
        Task DeleteBlockNumber(int blockNumberId);

        #endregion

        #region RootPhoneNumber

        Task<(IEnumerable<RootPhoneNumber>, int)> GetRootPhoneNumbers(int pageNumber, int pageSize, string searchText);
        Task<(RootPhoneNumber, string)> CreateRootPhoneNumber(PhoneNumber phoneNumber);
        Task<(RootPhoneNumber, string)> UpdateRootPhoneNumber(PhoneNumber phoneNumber);
        Task DeleteRootPhoneNumber(int id);

        #endregion

        #region SoundFile
        
        Task<(SoundFile, string)> UploadSoundFile(int clientId, MultipartFormDataContent content);
        Task<SoundFile> GetSoundFile(int id);
        Task<SoundData> GetSoundData(string soundId);        
        Task GetSoundFileData(string soundId);
        Task DeleteSoundFile(string soundId);
        Task<HttpResponseMessage> DownloadSoundFile(string soundId);

        #endregion

        #region PbxServer

        Task<(IEnumerable<PbxServer>, int)> GetPbxServers(int pageNumber, int pageSize, string searchText);
        Task<(PbxServer, string)> CreatePbxServer(PbxServer server);
        Task<PbxServer> GetPbxServer(string machineName);
        Task<(PbxServer, string)> UpdatePbxServer(string machineName, PbxServer server);
        Task DeletePbxServer(string machineName);

        #endregion

        #region StaticPeer

        Task<(IEnumerable<StaticPeer>, int)> GetStaticPeers(int pageNumber, int pageSize, string searchText);
        Task<(StaticPeer, string)> CreateStaticPeer(StaticPeer staticPeer);
        Task<StaticPeer> GetStaticPeer(int staticPeerId);
        Task<(StaticPeer, string)> UpdateStaticPeer(int staticPeerId, StaticPeer staticPeer);
        Task DeleteStaticPeer(int staticPeerId);

        #endregion

        #region MonitorStorageLocation

        Task<(IEnumerable<MonitorStorageLocation>, int)> GetMonitorStorageLocations(int pageNumber, int pageSize, string searchText);
        Task<(MonitorStorageLocation, string)> CreateMonitorStorageLocation(MonitorStorageLocation monitorStorageLocation);
        Task<MonitorStorageLocation> GetMonitorStorageLocation(int monitorStorageLocationId);
        Task<(MonitorStorageLocation, string)> UpdateMonitorStorageLocation(int monitorStorageLocationId, MonitorStorageLocation monitorStorageLocation);
        Task DeleteMonitorStorageLocation(int monitorStorageLocationId);

        #endregion
    }
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private readonly AuthenticationStateProvider _authProvider;
        private readonly ILocalStorageService _localStorageService;
        private readonly IAuthService _authService;

        public ApiService(
            HttpClient httpClient,
            AuthenticationStateProvider authProvider,
            ILocalStorageService localStorageService,
            IAuthService authService)
        {
            _httpClient = httpClient;
            _authProvider = authProvider;
            _localStorageService = localStorageService;
            _authService = authService;
        }

        private async Task TryRefreshToken()
        {
            var authState = await _authProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            var exp = user.FindFirst(c => c.Type.Equals("exp"));

            if (exp == null)
            {
                return;
            }

            var expTime = DateTimeOffset.FromUnixTimeSeconds(Convert.ToInt64(exp.Value));

            var timeUTC = DateTime.UtcNow;

            var diff = expTime - timeUTC;
            if (diff.TotalMinutes <= 2)
            {
                var token = await _localStorageService.GetItem<string>(Constant.STORAGE_ITEM_TOKEN);
                var refreshToken = await _localStorageService.GetItem<string>(Constant.STORAGE_ITEM_REFRESHTOKEN);
                TokenRequest tokenRequest = new TokenRequest
                {
                    token = token,
                    refreshToken = refreshToken
                };
                await _authService.RefreshToken(tokenRequest);
            }
        }

        #region Client

        public async Task<(IEnumerable<Client>, int)> GetClients(int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<Client>>>(
                $"/api/Clients?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<Client>> GetClients()
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<Client>>>(
                $"/api/Clients");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<Client>, int)> GetClients(int clientId, int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<Client>>>(
                $"/api/Clients/Clients/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<Client>> GetClients(int clientId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<Client>>>(
                $"/api/Clients/Clients/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(Client, string)> CreateClient(Client client)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<Client>>(
                $"/api/Clients",
                client);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<Client> GetClient(int clientId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<Client>>(
                $"/api/Clients/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(Client, string)> UpdateClient(int clientId, Client client)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<Client>>(
                $"/api/Clients/{clientId}",
                client);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return (response.Data, response.Message);
        }

        public async Task DeleteClient(int clientId)
        {
            await TryRefreshToken();

            var message = await _httpClient.DeleteAsync(
                $"/api/Clients/{clientId}");

            Console.Write(message);
        }

        public async Task<(bool, string)> GetPermission(string email, string password)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<bool>>(
                $"/api/Clients/Permission?Email={email}&Password={password}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<(IEnumerable<AutoAttendant>, int)> GetAutoAttendants(int clientId, int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<AutoAttendant>>>(
                $"/api/Clients/AutoAttendants/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<AutoAttendant>> GetAutoAttendants(int clientId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<AutoAttendant>>>(
                $"/api/Clients/AutoAttendants/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<BlockNumber>, int)> GetBlockNumbers(int clientId, int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<BlockNumber>>>(
                $"/api/Clients/BlockNumbers/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<BlockNumber>> GetBlockNumbers(int clientId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<BlockNumber>>>(
                $"/api/Clients/BlockNumbers/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<CallerIdPool>, int)> GetCallerIdPools(int clientId, int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<CallerIdPool>>>(
                $"/api/Clients/CallerIdPools/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<CallerIdPool>> GetCallerIdPools(int clientId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<CallerIdPool>>>(
                $"/api/Clients/CallerIdPools/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<CallFlow>, int)> GetCallFlows(int clientId, int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<CallFlow>>>(
                $"/api/Clients/CallFlows/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<CallFlow>> GetCallFlows(int clientId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<CallFlow>>>(
                $"/api/Clients/CallFlows/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<NumberRoute>, int)> GetNumberRoutes(int clientId, int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<NumberRoute>>>(
                $"/api/Clients/NumberRoutes/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<NumberRoute>> GetNumberRoutes(int clientId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<NumberRoute>>>(
                $"/api/Clients/NumberRoutes/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<Queue>, int)> GetQueues(int clientId, int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<Queue>>>(
                $"/api/Clients/Queues/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<Queue>> GetQueues(int clientId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<Queue>>>(
                $"/api/Clients/Queues/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<User>, int)> GetUsers(int clientId, int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<User>>>(
                $"/api/Clients/Users/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<User>> GetUsers(int clientId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<User>>>(
                $"/api/Clients/Users/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }

        public async Task<(IEnumerable<SoundFile>, int)> GetSoundFiles(int clientId, int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<SoundFile>>>(
                $"/api/Clients/SoundFiles/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<User>> GetVoicemailUsers(int clientId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<User>>>(
                $"/api/Clients/VoicemailUsers/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }

        public async Task<IEnumerable<DestinationType>> GetDestinationTypes()
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<DestinationType>>>(
                $"/api/Clients/DestinationTypes");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }

        public async Task<(IEnumerable<PbxTimeZone>, int)> GetTimeZones(int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<PbxTimeZone>>>(
                $"/api/Clients/PbxTimeZones?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<PbxTimeZone>> GetTimeZones()
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<PbxTimeZone>>>(
                $"/api/Clients/PbxTimeZones");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        #endregion

        #region AutoAttendant

        public async Task<(AutoAttendant, string)> CreateAutoAttendant(int clientId, AutoAttendant autoAttendant)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<AutoAttendant>>(
                $"/api/AutoAttendants/{clientId}",
                autoAttendant);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<AutoAttendant> GetAutoAttendant(int autoAttendantId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<AutoAttendant>>(
                $"/api/AutoAttendants/{autoAttendantId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(AutoAttendant, string)> UpdateAutoAttendant(int autoAttendantId, AutoAttendant autoAttendant)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<AutoAttendant>>(
                $"/api/AutoAttendants/{autoAttendantId}",
                autoAttendant);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteAutoAttendant(int autoAttendantId)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/AutoAttendants/{autoAttendantId}");
        }

        public async Task<AutoAttendant> GetTemplateAutoAttendant(int clientId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<AutoAttendant>>(
                $"/api/AutoAttendants/Template/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<GreetingSound> AssignSound(int autoAttendantId, GreetingType type, SoundFile soundFile)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<GreetingSound>>(
                $"/api/AutoAttendants/AssignSound/{autoAttendantId}?type={type}", soundFile);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<DigitRoute>, int)> GetDigitRoutes(int autoAttendantId, int pageNumber, int pageSize)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<DigitRoute>>>(
                $"/api/AutoAttendants/DigitRoutes/{autoAttendantId}?PageNumber={pageNumber}&PageSize={pageSize}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<(IEnumerable<DigitRoute>, int)> GetTemplateDigitRoutes(int pageNumber, int pageSize)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<DigitRoute>>>(
                $"/api/AutoAttendants/TemplateDigitRoutes?PageNumber={pageNumber}&PageSize={pageSize}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<(IEnumerable<DigitRoute>, string)> UpdateDigitRoutes(int autoAttendantId, List<DigitRoute> routes)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<List<DigitRoute>>>(
                $"/api/AutoAttendants/UpdateDigitRoutes/{autoAttendantId}",
                routes);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        #endregion

        #region User

        public async Task<(User, string)> CreateUser(int clientId, User user)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<User>>(
                $"/api/Users/{clientId}",
                user);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<User> GetUser(int userId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<User>>(
                $"/api/Users/{userId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(User, string)> UpdateUser(int userId, User user)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<User>>(
                $"/api/Users/{userId}",
                user);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return (response.Data, response.Message);
        }

        public async Task DeleteUser(int userId)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/Users/{userId}");
        }

        public async Task<WebPhoneInfo> GetWebPhoneInfo(int userId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<WebPhoneInfo>>(
                $"/api/Users/WebPhoneInfo/{userId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<IEnumerable<LicenseType>> GetLicenseTypes()
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<LicenseType>>>(
                $"/api/Users/LicenseTypes");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        #endregion

        #region Queue

        public async Task<(Queue, string)> CreateQueue(int clientId, Queue queue)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<Queue>>(
                $"/api/Queues/{clientId}",
                queue);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<Queue> GetQueue(int queueId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<Queue>>(
                $"/api/Queues/{queueId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(Queue, string)> UpdateQueue(int queueId, Queue queue)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<Queue>>(
                $"/api/Queues/{queueId}",
                queue);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteQueue(int queueId)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/Queues/{queueId}");
        }

        public async Task<IEnumerable<QueueType>> GetQueueTypes()
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<QueueType>>>(
                $"/api/Queues/QueueTypes");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<QueueMember>, int)> GetQueueMembers(int queueId, int pageNumber, int pageSize)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<QueueMember>>>(
                $"/api/Queues/Members/{queueId}?PageNumber={pageNumber}&PageSize={pageSize}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<QueueMember>> GetQueueMembers(int queueId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<QueueMember>>>(
                $"/api/Queues/Members/{queueId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }

        public async Task<(IEnumerable<QueueMember>, string)> AddQueueMembers(int queueId, User[] users)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<IEnumerable<QueueMember>>>(
                $"/api/Queues/Members/{queueId}", users);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return (response.Data, response.Message);
        }

        public async Task<IEnumerable<User>> GetEligibleQueueMembers(int queueId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<User>>>(
                $"/api/Queues/EligibleMembers/{queueId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<User>, int)> GetEligibleQueueMembers(int queueId, int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<User>>>(
                $"/api/Queues/EligibleMembers/{queueId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<(QueueMember, string)> UpdateQueueMember(int memberId, QueueMember queueMember)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<QueueMember>>(
                $"/api/QueueMembers/{memberId}",
                queueMember);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteQueueMember(int memberId)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/Queues/Members/{memberId}");
        }

        public async Task<(IEnumerable<QueueSupervisor>, int)> GetQueueSupervisors(int queueId, int pageNumber, int pageSize)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<QueueSupervisor>>>(
                $"/api/Queues/Supervisors/{queueId}?PageNumber={pageNumber}&PageSize={pageSize}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<QueueSupervisor>> GetQueueSupervisors(int queueId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<QueueSupervisor>>>(
                $"/api/Queues/Supervisors/{queueId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<QueueSupervisor>, string)> AddQueueSupervisors(int queueId, User[] users)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<IEnumerable<QueueSupervisor>>>(
                $"/api/Queues/Supervisors/{queueId}", users);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return (response.Data, response.Message);
        }

        public async Task<IEnumerable<User>> GetEligibleQueueSupervisors(int queueId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<User>>>(
                $"/api/Queues/EligibleSupervisors/{queueId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }

        public async Task<(IEnumerable<User>, int)> GetEligibleQueueSupervisors(int queueId, int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<User>>>(
                $"/api/Queues/EligibleSupervisors/{queueId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task DeleteQueueSupervisor(int supervisorId)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/Queues/Supervisors/{supervisorId}");
        }

        #endregion

        #region CallerIdPool

        public async Task<(CallerIdPool, string)> CreateCallerIdPool(int clientId, CallerIdPool callerIdPool)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<CallerIdPool>>(
                $"/api/CallerIdPools/{clientId}",
                callerIdPool);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<CallerIdPool> GetCallerIdPool(int poolId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<CallerIdPool>>(
                $"/api/CallerIdPools/{poolId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(CallerIdPool, string)> UpdateCallerIdPool(int poolId, CallerIdPool callerIdPool)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<CallerIdPool>>(
                $"/api/CallerIdPools/{poolId}",
                callerIdPool);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteCallerIdPool(int poolId)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/CallerIdPools/{poolId}");
        }

        public async Task<IEnumerable<PoolType>> GetCallerIdPoolTypes()
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<PoolType>>>(
                $"/api/CallerIdPools/CallerIdPoolTypes");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        #endregion

        #region CallFlow

        public async Task<(CallFlow, string)> CreateCallFlow(int clientId, CallFlow callFlow)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<CallFlow>>(
                $"/api/CallFlows/{clientId}",
                callFlow);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<CallFlow> GetCallFlow(int callFlowId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<CallFlow>>(
                $"/api/CallFlows/{callFlowId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(CallFlow, string)> UpdateCallFlow(int callFlowId, CallFlow callFlow)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<CallFlow>>(
                $"/api/CallFlows/{callFlowId}",
                callFlow);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteCallFlow(int callFlowId)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/CallFlows/{callFlowId}");
        }

        public async Task<(CallFlow, string)> CreateExtension(int callFlowId, Extension extension)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<CallFlow>>(
                $"/api/CallFlows/Extensions/{callFlowId}",
                extension);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<(CallFlow, string)> UpdateExtensions(int callFlowId, List<Extension> extensions)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<CallFlow>>(
                $"/api/CallFlows/Extensions/{callFlowId}",
                extensions);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteExtension(int callFlowId, string extensionName)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/CallFlows/Extensions/{callFlowId}/{extensionName}");
        }

        public async Task<(CallFlow, string)> CreateStep(int callFlowId, Step step)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<CallFlow>>(
                $"/api/CallFlows/Steps/{callFlowId}",
                step);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return (response.Data, response.Message);
        }

        public async Task<(CallFlow, string)> UpdateStep(int callFlowId, Step step)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<CallFlow>>(
                $"/api/CallFlows/Steps/{callFlowId}",
                step);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return (response.Data, response.Message);
        }

        public async Task DeleteStep(int callFlowId, int stepId)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/CallFlows/Steps/{callFlowId}/{stepId}");
        }

        public async Task<CallFlow> GetTemplateCallFlow(int clientId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<CallFlow>>(
                $"/api/CallFlows/Template/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<IEnumerable<DestinationType>> GetCallFlowDestinationTypes()
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<DestinationType>>>(
                $"/api/CallFlows/DestinationTypes");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        #endregion

        #region NumberRoute

        public async Task<(NumberRoute, string)> CreateNumberRoute(int clientId, NumberRoute numberRoute)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<NumberRoute>>(
                $"/api/NumberRoutes/{clientId}",
                numberRoute);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<NumberRoute> GetNumberRoute(int numberRouteId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<NumberRoute>>(
                $"/api/NumberRoutes/{numberRouteId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(NumberRoute, string)> UpdateNumberRoute(int numberRouteId, NumberRoute numberRoute)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<NumberRoute>>(
                $"/api/NumberRoutes/{numberRouteId}",
                numberRoute);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return (response.Data, response.Message);
        }

        public async Task DeleteNumberRoute(int numberRouteId)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/NumberRoutes/{numberRouteId}");
        }

        public async Task<(IEnumerable<PhoneNumber>, int)> GetEligiblePhoneNumbers(int clientId, int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<PhoneNumber>>>(
                $"/api/NumberRoutes/EligiblePhoneNumbers/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<PhoneNumber>> GetEligiblePhoneNumbers(int clientId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<PhoneNumber>>>(
                $"/api/NumberRoutes/EligiblePhoneNumbers/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<UserLite>, int)> GetEligibleFirstUsers(int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<UserLite>>>(
                $"/api/NumberRoutes/EligibleFirstUsers?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }
        public async Task<IEnumerable<UserLite>> GetEligibleFirstUsers()
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<UserLite>>>(
                $"/api/NumberRoutes/EligibleFirstUsers");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        #endregion

        #region BlockNumber

        public async Task<(BlockNumber, string)> CreateBlockNumber(int clientId, BlockNumber blockNumber)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<BlockNumber>>(
                $"/api/BlockNumbers/{clientId}",
                blockNumber);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<BlockNumber> GetBlockNumber(int blockNumberId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<BlockNumber>>(
                $"/api/BlockNumbers/{blockNumberId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(BlockNumber, string)> UpdateBlockNumber(int blockNumberId, BlockNumber blockNumber)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<BlockNumber>>(
                $"/api/BlockNumbers/{blockNumberId}",
                blockNumber);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteBlockNumber(int blockNumberId)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/BlockNumbers/{blockNumberId}");
        }

        #endregion

        #region RootPhoneNumber

        public async Task<(IEnumerable<RootPhoneNumber>, int)> GetRootPhoneNumbers(int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<RootPhoneNumber>>>(
                $"/api/RootPhoneNumbers?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<(RootPhoneNumber, string)> CreateRootPhoneNumber(PhoneNumber phoneNumber)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<RootPhoneNumber>>(
                $"/api/RootPhoneNumbers",
                phoneNumber);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<(RootPhoneNumber, string)> UpdateRootPhoneNumber(PhoneNumber phoneNumber)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<RootPhoneNumber>>(
                $"/api/RootPhoneNumbers",
                phoneNumber);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteRootPhoneNumber(int id)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/RootPhoneNumbers/{id}");
        }

        #endregion

        #region SoundFile

        public async Task<(SoundFile, string)> UploadSoundFile(int clientId, MultipartFormDataContent content)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostAsync(
                $"/api/SoundFiles/Upload/{clientId}",
                content);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception();
            }

            var result = JsonSerializer.Deserialize<Response<SoundFile>>(
                await response.Content.ReadAsStringAsync(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });


            if (!result.Succeeded)
            {
                throw new ResponseException(result.Error);
            }

            return (result.Data, result.Message);
        }

        public async Task<SoundFile> GetSoundFile(int id)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<SoundFile>>(
                $"/api/SoundFiles/{id}");

            if (!response.Succeeded)
            {
                return null;
            }

            return response.Data;
        }

        public async Task<SoundData> GetSoundData(string soundId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<SoundData>>(
                $"/api/SoundFiles/SoundData/{soundId}");

            if (!response.Succeeded)
            {
                return null;
            }

            return response.Data;
        }

        public async Task GetSoundFileData(string soundId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetAsync(
                $"/api/SoundFiles/SoundFile/{soundId}");
        }

        public async Task DeleteSoundFile(string soundId)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/SoundFiles/{soundId}");
        }

        public async Task<HttpResponseMessage> DownloadSoundFile(string soundId)
        {
            var response = await _httpClient.GetAsync(
                $"/api/SoundFiles/Download/{soundId}");

            return response;
        }

        #endregion

        #region PbxServer

        public async Task<(IEnumerable<PbxServer>, int)> GetPbxServers(int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<PbxServer>>>(
                $"/api/PbxServers?PageNumber ={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<(PbxServer, string)> CreatePbxServer(PbxServer server)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<PbxServer>>(
                $"/api/PbxServers",
                server);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<PbxServer> GetPbxServer(string machineName)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<PbxServer>>(
                $"/api/PbxServers/{machineName}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(PbxServer, string)> UpdatePbxServer(string machineName, PbxServer server)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<PbxServer>>(
                $"/api/PbxServers/{machineName}",
                server);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeletePbxServer(string machineName)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/PbxServers/{machineName}");
        }

        #endregion

        #region StaticPeer

        public async Task<(IEnumerable<StaticPeer>, int)> GetStaticPeers(int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<StaticPeer>>>(
                $"/api/StaticPeers?PageNumber ={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<(StaticPeer, string)> CreateStaticPeer(StaticPeer staticPeer)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<StaticPeer>>(
                $"/api/StaticPeers",
                staticPeer);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<StaticPeer> GetStaticPeer(int staticPeerId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<StaticPeer>>(
                $"/api/StaticPeers/{staticPeerId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(StaticPeer, string)> UpdateStaticPeer(int staticPeerId, StaticPeer staticPeer)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<StaticPeer>>(
                $"/api/StaticPeers/{staticPeerId}",
                staticPeer);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteStaticPeer(int staticPeerId)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/StaticPeers/{staticPeerId}");
        }

        #endregion

        #region MonitorStorageLocation

        public async Task<(IEnumerable<MonitorStorageLocation>, int)> GetMonitorStorageLocations(int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<MonitorStorageLocation>>>(
                $"/api/MonitorStorageLocaions?PageNumber ={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<(MonitorStorageLocation, string)> CreateMonitorStorageLocation(MonitorStorageLocation monitorStorageLocation)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<MonitorStorageLocation>>(
                $"/api/MonitorStorageLocaions",
                monitorStorageLocation);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<MonitorStorageLocation> GetMonitorStorageLocation(int monitorStorageLocationId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<MonitorStorageLocation>>(
                $"/api/MonitorStorageLocaions/{monitorStorageLocationId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(MonitorStorageLocation, string)> UpdateMonitorStorageLocation(int monitorStorageLocationId, MonitorStorageLocation monitorStorageLocation)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<MonitorStorageLocation>>(
                $"/api/MonitorStorageLocaions/{monitorStorageLocationId}",
                monitorStorageLocation);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteMonitorStorageLocation(int monitorStorageLocationId)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/MonitorStorageLocaions/{monitorStorageLocationId}");
        }

        #endregion
    }
}
