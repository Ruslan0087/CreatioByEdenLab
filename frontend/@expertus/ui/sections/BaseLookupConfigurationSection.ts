import { BaseSection } from '@edenlabllc/sdk/ui/7x';

export default class BaseLookupConfigurationSection extends BaseSection {
  private getGridData: () => any;

  public constructor() {
    super(undefined!);
  }

  protected override mixins: Record<string, any> = {
    ConfigurationGridUtilites: 'Terrasoft.ConfigurationGridUtilities'
  };

  /**
   * @inheritDoc ConfigurationGridUtilites#addNewRowToCollection
   * @override
   */
  public addNewRowToCollection(newRow: any): void {
    this.mixins.ConfigurationGridUtilites.addNewRowToCollection.apply(this, arguments);
    newRow.setValidationConfig();
  }

  /**
   * @inheritDoc GridUtilitiesV2#onGridDataLoaded
   * @override
   */
  public onGridDataLoaded(): void {
    this.callBase(arguments);
    this.getGridData()?.each(x => x.setValidationConfig());
  }
}
