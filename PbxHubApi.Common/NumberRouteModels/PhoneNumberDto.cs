using System;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.NumberRouteModels
{
    public class PhoneNumberDto
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public DateTime EntryDate { get; set; }
        public long PhoneNumber1 { get; set; }
        public bool Archive { get; set; }

        public static PhoneNumberDto ToDto(PhoneNumber p) =>
            new PhoneNumberDto
            {
                Id = p.Id,
                ClientId = p.ClientId,
                EntryDate = p.EntryDate,
                PhoneNumber1 = p.PhoneNumber1,
                Archive = p.Archive
            };

        public static PhoneNumber FromDto(PhoneNumberDto p) =>
            new PhoneNumber
            {
                Id = p.Id,
                ClientId = p.ClientId,
                EntryDate = p.EntryDate,
                PhoneNumber1 = p.PhoneNumber1,
                Archive = p.Archive
            };
    }
}
