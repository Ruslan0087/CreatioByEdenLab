import { BaseSection, OpenCardInChainConfig } from '@edenlabllc/sdk/ui/7x';

export default class CampaignParameterInMailingLookupSection extends BaseSection {
  public constructor() {
    super('EdlCampaignParameterInMailing');
  }

  /**
   * @inheritDoc BaseLookupConfigurationSection#addRecord
   * @override
   */
  public addRecord(typeColumnValue: string): void {
    this.openCardInChain({
      schemaName: this.getEditPageSchemaName(typeColumnValue),
      operation: 'add',
      moduleId: this.getChainCardModuleSandboxId(typeColumnValue)
    } as OpenCardInChainConfig);
  }

  public getEditPageSchemaName(typeUId: string): string | undefined {
    return this.callBase(arguments);
  }

  public getChainCardModuleSandboxId(typeColumnValue: string): string {
    return this.callBase(arguments);
  }
}
