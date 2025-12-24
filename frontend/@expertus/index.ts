import { configure } from './bootstrap';
import ContactPage from "./ui/pages/ContactPage";
import DirectionInContactDetail from "./ui/details/DirectionInContactDetail";
import BaseEditableDetail from "./ui/details/BaseEditableDetail";
import DirectionInContactPage from "./ui/pages/DirectionInContactPage";
import { EdlEmailCampaignTemplate_FormPage } from "./ui/pages/email-campaigns-template-form-page";
import { EdlEmailCampaign_FormPage, EdlEmailCampaign_FormPage_Validators } from './ui/pages/email-campaign-form-page';
import ContactCommunicationDetail from "./ui/details/ContactCommunicationDetail";
import { constants } from './db/consts';
import LookupSection from "./ui/sections/LookupSection";
import BaseReadOnlyLookupConfigurationSection from "./ui/sections/BaseReadOnlyLookupConfigurationSection";
import OrderPage from "./ui/pages/OrderPage";
import ReceiptPage from './ui/pages/ReceiptPage';
import OrderProductPage from "./ui/pages/OrderProductPage";
import ActivitySection from './ui/sections/ActivitySection';
import ContractPage from "./ui/pages/ContractPage";
import AccountPage from "./ui/pages/AccountPage";
import LeadPage from './ui/pages/LeadPage';
import OrderProductDetail from './ui/details/OrderProductDetail';
import ContactSection from "./ui/sections/ContactSection";
import { EdlUpdateContactsJob_MiniPage } from './ui/pages/update-contacts-job-mini-page';
import WordPrintablePage from "./ui/pages/WordPrintablePage";
import InvoiceInOrderDetail from "./ui/details/InvoiceInOrderDetail";
import { EdlCampaignParameterInMailing_MiniPage } from './ui/pages/campaign-parameters-in-mailing-mini-page';
import BasePageV2 from "./ui/pages/BasePageV2";
import BaseSectionV2 from "./ui/sections/BaseSectionV2";
import CampaignParameterInMailingLookupSection from "./ui/sections/CampaignParameterInMailingLookupSection";
import LeadSection from "./ui/sections/LeadSection";
import LicensesPage from './ui/pages/LicensesPage';
import EmailPage from "./ui/pages/EmailPage";
import ActivityDetail from './ui/details/ActivityDetail';
import ActivityPage from "./ui/pages/ActivityPage";
import { Cases_FormPage, Cases_FormPage_Converters } from "./ui/pages/cases-form-page";
import { EdlContactSearch_MiniPage } from "./ui/pages/contact-search-mini-page";
import { AccountBillingInfo_MiniPage } from "./ui/pages/account-billing-info-mini-page";
import { Contacts_FormPage } from "./ui/pages/contacts-form-page";
import { EdlPrintFormSettings_PreconfiguredPage } from "./ui/pages/print-form-settings-preconfigured-page";
import { Documents_FormPage, Documents_FormPage_Converters } from "./ui/pages/documents-form-page";
import { Leads_FormPage } from "./ui/pages/leads-form-page";
import DocumentLinkDetail from "./ui/details/DocumentLinkDetail";
import { EdlActivityReassignOwnerNewDate_PreconfiguredPage } from './ui/pages/activity-reassign-owner-new-date-preconfigured-page';
import { lcz } from '@edenlabllc/sdk/ui/freedom-ui';
import { EdlMcferCampaign_FormPage, EdlMcferCampaign_FormPage_Validators } from './ui/pages/mcfer-campaign-form-page';
import { EdlLots_FormPage, EdlLots_FormPage_Validators } from './ui/pages/lots-form-page';
import { EdlReceipts_FormPage } from './ui/pages/receipts-form-page';
import { Products_FormPage } from './ui/pages/products-form-page';
import {
  EdlQueueItemNextProcessingDate_MiniPage,
  EdlQueueItemNextProcessingDate_MiniPage_Validators
} from "./ui/pages/queue-item-next-processing-date-mini-page";
import { EdlOrderLot_SearchPage } from "./ui/pages/order-lot-search-page";
import MainHeaderSchema from "./ui/client-schemas/MainHeaderSchema";
import BaseLookupConfigurationSection from "./ui/sections/BaseLookupConfigurationSection";
import EdlNomenclatureAndContractDetailPage from './ui/pages/EdlNomenclatureAndContractDetailPage';

export = {
  configure: configure,
  db: {
    const: constants
  },
  lcz: lcz,
  ui: {
    pages: {
      ContactPage: new ContactPage(),
      DirectionInContactPage: new DirectionInContactPage(),
      EdlEmailCampaignTemplate_FormPage,
      EdlEmailCampaign_FormPage,
      OrderPage: new OrderPage(),
      ReceiptPage: new ReceiptPage(),
      OrderProductPage: new OrderProductPage(),
      ContractPage: new ContractPage(),
      AccountPage: new AccountPage(),
      LeadPage: new LeadPage(),
      LicensesPage: new LicensesPage(),
      EmailPage: new EmailPage(),
      EdlUpdateContactsJob_MiniPage,
      WordPrintablePage: new WordPrintablePage(),
      EdlCampaignParameterInMailing_MiniPage,
      BasePageV2: new BasePageV2(),
      ActivityPage: new ActivityPage(),
      Cases_FormPage,
      EdlContactSearch_MiniPage,
      AccountBillingInfo_MiniPage,
      Contacts_FormPage,
      EdlPrintFormSettings_PreconfiguredPage,
      Documents_FormPage,
      Leads_FormPage,
      EdlActivityReassignOwnerNewDate_PreconfiguredPage,
      EdlMcferCampaign_FormPage,
      EdlLots_FormPage,
      EdlReceipts_FormPage,
      Products_FormPage,
      EdlQueueItemNextProcessingDate_MiniPage,
      EdlOrderLot_SearchPage,
      EdlNomenclatureAndContractDetailPage: new EdlNomenclatureAndContractDetailPage()
    },
    details: {
      BaseEditableDetail: new BaseEditableDetail(),
      DirectionInContactDetail: new DirectionInContactDetail(),
      ContactCommunicationDetail: new ContactCommunicationDetail(),
      OrderProductDetail: new OrderProductDetail(),
      InvoiceInOrderDetail: new InvoiceInOrderDetail(),
      ActivityDetail: new ActivityDetail(),
      DocumentLinkDetail: new DocumentLinkDetail()
    },
    sections: {
      LookupSection: new LookupSection(),
      BaseReadOnlyLookupConfigurationSection: new BaseReadOnlyLookupConfigurationSection(),
      ActivitySection: new ActivitySection(),
      ContactSection: new ContactSection(),
      BaseSectionV2: new BaseSectionV2(),
      CampaignParameterInMailingLookupSection: new CampaignParameterInMailingLookupSection(),
      LeadSection: new LeadSection(),
      BaseLookupConfigurationSection: new BaseLookupConfigurationSection()
    },
    validators: {
      EdlMcferCampaign_FormPage_Validators,
      EdlQueueItemNextProcessingDate_MiniPage_Validators,
      EdlEmailCampaign_FormPage_Validators,
      EdlLots_FormPage_Validators
    },
    converters: {
      Cases_FormPage_Converters,
      Documents_FormPage_Converters
    },
    client_schemas: {
      MainHeaderSchema: new MainHeaderSchema()
    }
  }
};
