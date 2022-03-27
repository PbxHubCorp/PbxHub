namespace PbxHubApi.Common.NumberRouteModels
{
    public class CallerIdPool
    {
        public CallerIdPool()
        {
            PoolType = new PoolType();
        }

        public int PoolId { get; set; }
        public int ClientId { get; set; }
        public string PoolName { get; set; }
        public PoolType PoolType { get; set; }
    }

    public class PoolType
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
