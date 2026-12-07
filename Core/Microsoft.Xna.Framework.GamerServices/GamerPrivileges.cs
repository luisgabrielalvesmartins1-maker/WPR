namespace Microsoft.Xna.Framework.GamerServices
{
    public sealed class GamerPrivileges
    {
        internal GamerPrivileges()
        {
        }

        public GamerPrivilegeSetting AllowCommunication
        {
            get => GamerPrivilegeSetting.Everyone;
        }

        public bool AllowOnlineSessions
        {
            get => true;
        }

        public GamerPrivilegeSetting AllowProfileViewing
        {
            get => GamerPrivilegeSetting.Everyone;
        }

        public bool AllowPurchaseContent
        {
            get => true;
        }

        public bool AllowTradeContent
        {
            get => true;
        }

        public GamerPrivilegeSetting AllowUserCreatedContent
        {
            get => GamerPrivilegeSetting.Everyone;
        }
    }
}
