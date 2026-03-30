using System.ComponentModel;

namespace EnterpriseGatewayPortal.Core.Enums
{
    public enum SecurityQues
    {
        [Description("Which is your favourite car?")]
        favouritecar = 1,
        [Description("Which is your favourite city?")]
        favoritecity = 2,
        [Description("Which is your first college name?")]
        firstcollege = 3,
        [Description("What is  maiden name of your mother?")]
        maidenMother = 4,
        [Description("Which was your first school ?")]
        firstSchool = 5,
        [Description("Who is your favourite actor/actress?")]
        favouriteactor = 6
    }
}
