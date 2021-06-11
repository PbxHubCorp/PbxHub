namespace PbxHub.Common
{
    public class CallerIdPool
    {
        public int poolId { get; set; }
        public int clientId { get; set; }
        public string poolName { get; set; }
        public PoolType poolType { get; set; }

        public string poolTypeName
        {
            get
            {
                if (poolType != null)
                {
                    return poolType.name;
                }
                return null;
            }
            set
            {
                if (poolType == null)
                {
                    poolType = new PoolType();
                }
                poolType.name = value;
            }
        }
    }
}
