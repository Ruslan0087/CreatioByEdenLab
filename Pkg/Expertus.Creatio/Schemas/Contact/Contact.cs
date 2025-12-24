using System.Linq;

namespace Terrasoft.Configuration
{
    public partial class Contact_Expertus_CreatioEventsProcess<TEntity>
	{
        public override void FillSgmOrNameField()
        {
            var changedColumns = Entity.GetChangedColumnValues();

            if (changedColumns.Any(x => x.Name == "Surname") ||
                NamePartColumnChanged(changedColumns, "GivenName") ||
                NamePartColumnChanged(changedColumns, "MiddleName"))
            {
                SetName(Entity as Contact);
            }
            else if (NamePartColumnChanged(changedColumns, "Name"))
            {
                SetSgm(Entity as Contact);
            }
        }
    }
}

