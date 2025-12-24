define("ContractSectionV2", [], function() {
	return {
		entitySchemaName: "Contract",
		messages: {
			"BtcReinitSectionPrintForms": {
				mode: Terrasoft.MessageMode.PTP,
				direction: Terrasoft.MessageDirectionType.SUBSCRIBE
			},
		},
		attributes: {
			"BtcPaymentInInstallmentsContractMTSFER": {//01. Договір ліцензії оплата частинами ТОВ “МЦФЕР”
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcPaymentInInstallmentsContractTeplyakova": {//02. Договір ліцензії оплата част-ми ФОП Теплякова
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcLicenseContractMTSFER": {//03. Договір ліцензії ТОВ “МЦФЕР”
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcLicenseContractTeplyakova": {//04. Договір ліцензії ФОП Теплякова
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcSubNoDateContractMTSFER": {//05. Договір підписки без дат ТОВ “МЦФЕР”
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcSubNoDateContractTeplyakova": {//06. Договір підписки без дат ФОП Теплякова
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcSubscribersContractMTSFER": {//07. Договір підписки ТОВ “МЦФЕР”
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcSubscribersContractTeplyakova": {//08. Договір підписки ФОП Теплякова
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcServicesContractTeplyakova": {//09. Договір послуги ФОП Теплякова
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcSeminarRecordContractMTSFER": {//10. Договір семінари запис ТОВ “МЦФЕР”
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcSeminarRecordContractTeplyakova": {//12. Договір семінари запис ФОП Теплякова
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcSeminarOnlineContractMTSFER": {//13. Договір семінари онлайн ТОВ “МЦФЕР”:
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcSeminarOnlineContractTeplyakova": {//14. Договір семінари онлайн ФОП Теплякова
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcSeminarOfflineAbroadContractMTSFER": {//15. Договір семінари офлайн зарубіж ТОВ “МЦФЕР”
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcSeminarOfflineAbroadContractTeplyakova": {//16. Договір семінари офл. заруб ФОП Теплякова Н.І.
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcSeminarOfflineKyivContractMTSFER": {//17. Договір семінари офлайн Київ ТОВ “МЦФЕР”
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcSeminarOfflineKyivContractTeplyakova": {//18. Договір семінари офл-н Київ ФОП Теплякова Н.І.
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcSeminarOfflineUkrainContractMTSFER": {//19. Договір семінари офлайн Україна ТОВ “МЦФЕР”
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcSeminarOfflineUkrainContractTeplyakova": {//20. Договір семінари офлайн Україна ФОП Теплякова
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcSchoolContractMTSFER": {//21. Договір школа ТОВ “МЦФЕР”
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
			"BtcSchoolContractTeplyakova": {//22. Договір школа ФОП Теплякова
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
		},
		details: /**SCHEMA_DETAILS*/{}/**SCHEMA_DETAILS*/,
		diff: /**SCHEMA_DIFF*/[]/**SCHEMA_DIFF*/,
		methods: {
			init: function(){
				this.callParent(arguments);
				this.sandbox.subscribe("BtcReinitSectionPrintForms", this.initCardPrintForms, this);
			},
			initCardPrintForms: function(callback, scope) {
				this.callParent([function() {
					var menuCollection = this.get(this.moduleCardPrintFormsCollectionName);
					if (Ext.isEmpty(menuCollection)) {
						this.preparePrintFormsMenuCollection(printFormsMenuCollection);
						menuCollection = this.preparePrintButtonCollection(this.moduleCardPrintFormsCollectionName);
					}
					var btcPaymentInInstallmentsContractMTSFER = menuCollection.collection.getByKey("2484bfe0-7e14-1770-cd78-059f9ca195ad");//01. Договір ліцензії оплата частинами ТОВ “МЦФЕР”
					var btcPaymentInInstallmentsContractTeplyakova = menuCollection.collection.getByKey("cfa4c10b-e668-5af9-eede-351710613db6");//02. Договір ліцензії оплата част-ми ФОП Теплякова
					var btcLicenseContractMTSFER = menuCollection.collection.getByKey("92e28fcf-3f5f-3f1d-097d-5ed96a5a10cf");//03. Договір ліцензії ТОВ “МЦФЕР”
					var btcLicenseContractTeplyakova = menuCollection.collection.getByKey("9f02174e-5274-9202-2adb-dc761ad6827f");//04. Договір ліцензії ФОП Теплякова
					var btcSubNoDateContractMTSFER = menuCollection.collection.getByKey("ab44679f-6d56-6429-56b4-a1960e5a0db1");//05. Договір підписки без дат ТОВ “МЦФЕР”
					var btcSubNoDateContractTeplyakova = menuCollection.collection.getByKey("20174b87-f499-22c1-acda-f2c686f9136b");//06. Договір підписки без дат ФОП Теплякова
					var btcSubscribersContractMTSFER = menuCollection.collection.getByKey("fe83535f-fc91-b70a-5354-6e266dd9804f");//07. Договір підписки ТОВ “МЦФЕР”
					var btcSubscribersContractTeplyakova = menuCollection.collection.getByKey("a5460e24-b257-c117-ee90-222abc47fb16");//08. Договір підписки ФОП Теплякова
					var btcServicesContractTeplyakova = menuCollection.collection.getByKey("847ebf39-bb8f-f956-d655-ba7fa45bf3db");//09. Договір послуги ФОП Теплякова
					var btcSeminarRecordContractMTSFER = menuCollection.collection.getByKey("790803db-84af-9563-ead8-114c33a82de1");//10. Договір семінари запис ТОВ “МЦФЕР”
					var btcSeminarRecordContractTeplyakova = menuCollection.collection.getByKey("cadec057-a95b-59d3-cc87-463107ddbc15");//12. Договір семінари запис ФОП Теплякова
					var btcSeminarOnlineContractMTSFER = menuCollection.collection.getByKey("d042e935-f5fc-1fe3-6ff8-c79ef7ce5833");//13. Договір семінари онлайн ТОВ “МЦФЕР”:
					var btcSeminarOnlineContractTeplyakova = menuCollection.collection.getByKey("1b9b844f-177c-60d5-7f1c-6cff82300e54");//14. Договір семінари онлайн ФОП Теплякова
					var btcSeminarOfflineAbroadContractMTSFER = menuCollection.collection.getByKey("8d8a0673-f9bf-2a94-fb20-f507c2a42249");//15. Договір семінари офлайн зарубіж ТОВ “МЦФЕР”
					var btcSeminarOfflineAbroadContractTeplyakova = menuCollection.collection.getByKey("5add2594-1ca8-fbfa-7432-cc5e2935fb1b");//16. Договір семінари офл. заруб ФОП Теплякова Н.І.
					var btcSeminarOfflineKyivContractMTSFER = menuCollection.collection.getByKey("91cd383f-9899-ef7c-7cb6-edf9f2aecef1");//17. Договір семінари офлайн Київ ТОВ “МЦФЕР”
					var btcSeminarOfflineKyivContractTeplyakova = menuCollection.collection.getByKey("a5c3c342-840d-11e2-0617-4e43252abc32");//18. Договір семінари офл-н Київ ФОП Теплякова Н.І.
					var btcSeminarOfflineUkrainContractMTSFER = menuCollection.collection.getByKey("f5d4229b-dd98-3dcc-a034-2ec7ef867849");//19. Договір семінари офлайн Україна ТОВ “МЦФЕР”
					var btcSeminarOfflineUkrainContractTeplyakova = menuCollection.collection.getByKey("933ddd65-fd9b-a176-444c-8fccdece85a2");//20. Договір семінари офлайн Україна ФОП Теплякова
					var btcSchoolContractMTSFER = menuCollection.collection.getByKey("f45a3722-b0d4-be86-04ab-1c73dddb7322");//21. Договір школа ТОВ “МЦФЕР”
					var btcSchoolContractTeplyakova = menuCollection.collection.getByKey("0b70d923-c5dd-6050-04ec-e11c130d2610");//22. Договір школа ФОП Теплякова
					if (!Ext.isEmpty(btcPaymentInInstallmentsContractMTSFER)) {
						btcPaymentInInstallmentsContractMTSFER.set("Enabled", {"bindTo": "BtcPaymentInInstallmentsContractMTSFER"});
					}
					if (!Ext.isEmpty(btcPaymentInInstallmentsContractTeplyakova)) {
						btcPaymentInInstallmentsContractTeplyakova.set("Enabled", {"bindTo": "BtcPaymentInInstallmentsContractTeplyakova"});
					}
					if (!Ext.isEmpty(btcLicenseContractMTSFER)) {
						btcLicenseContractMTSFER.set("Enabled", {"bindTo": "BtcLicenseContractMTSFER"});
					}
					if (!Ext.isEmpty(btcLicenseContractTeplyakova)) {
						btcLicenseContractTeplyakova.set("Enabled", {"bindTo": "BtcLicenseContractTeplyakova"});
					}
					if (!Ext.isEmpty(btcSubNoDateContractMTSFER)) {
						btcSubNoDateContractMTSFER.set("Enabled", {"bindTo": "BtcSubNoDateContractMTSFER"});
					}
					if (!Ext.isEmpty(btcSubNoDateContractTeplyakova)) {
						btcSubNoDateContractTeplyakova.set("Enabled", {"bindTo": "BtcSubNoDateContractTeplyakova"});
					}
					if (!Ext.isEmpty(btcSubscribersContractMTSFER)) {
						btcSubscribersContractMTSFER.set("Enabled", {"bindTo": "BtcSubscribersContractMTSFER"});
					}
					if (!Ext.isEmpty(btcSubscribersContractTeplyakova)) {
						btcSubscribersContractTeplyakova.set("Enabled", {"bindTo": "BtcSubscribersContractTeplyakova"});
					}
					if (!Ext.isEmpty(btcServicesContractTeplyakova)) {
						btcServicesContractTeplyakova.set("Enabled", {"bindTo": "BtcServicesContractTeplyakova"});
					}
					if (!Ext.isEmpty(btcSeminarRecordContractMTSFER)) {
						btcSeminarRecordContractMTSFER.set("Enabled", {"bindTo": "BtcSeminarRecordContractMTSFER"});
					}
					if (!Ext.isEmpty(btcSeminarRecordContractTeplyakova)) {
						btcSeminarRecordContractTeplyakova.set("Enabled", {"bindTo": "BtcSeminarRecordContractTeplyakova"});
					}
					if (!Ext.isEmpty(btcSeminarOnlineContractMTSFER)) {
						btcSeminarOnlineContractMTSFER.set("Enabled", {"bindTo": "BtcSeminarOnlineContractMTSFER"});
					}
					if (!Ext.isEmpty(btcSeminarOnlineContractTeplyakova)) {
						btcSeminarOnlineContractTeplyakova.set("Enabled", {"bindTo": "BtcSeminarOnlineContractTeplyakova"});
					}
					if (!Ext.isEmpty(btcSeminarOfflineAbroadContractMTSFER)) {
						btcSeminarOfflineAbroadContractMTSFER.set("Enabled", {"bindTo": "BtcSeminarOfflineAbroadContractMTSFER"});
					}
					if (!Ext.isEmpty(btcSeminarOfflineAbroadContractTeplyakova)) {
						btcSeminarOfflineAbroadContractTeplyakova.set("Enabled", {"bindTo": "BtcSeminarOfflineAbroadContractTeplyakova"});
					}
					if (!Ext.isEmpty(btcSeminarOfflineKyivContractMTSFER)) {
						btcSeminarOfflineKyivContractMTSFER.set("Enabled", {"bindTo": "BtcSeminarOfflineKyivContractMTSFER"});
					}
					if (!Ext.isEmpty(btcSeminarOfflineKyivContractTeplyakova)) {
						btcSeminarOfflineKyivContractTeplyakova.set("Enabled", {"bindTo": "BtcSeminarOfflineKyivContractTeplyakova"});
					}
					if (!Ext.isEmpty(btcSeminarOfflineUkrainContractMTSFER)) {
						btcSeminarOfflineUkrainContractMTSFER.set("Enabled", {"bindTo": "BtcSeminarOfflineUkrainContractMTSFER"});
					}
					if (!Ext.isEmpty(btcSeminarOfflineUkrainContractTeplyakova)) {
						btcSeminarOfflineUkrainContractTeplyakova.set("Enabled", {"bindTo": "BtcSeminarOfflineUkrainContractTeplyakova"});
					}
					if (!Ext.isEmpty(btcSchoolContractMTSFER)) {
						btcSchoolContractMTSFER.set("Enabled", {"bindTo": "BtcSchoolContractMTSFER"});
					}
					if (!Ext.isEmpty(btcSchoolContractTeplyakova)) {
						btcSchoolContractTeplyakova.set("Enabled", {"bindTo": "BtcSchoolContractTeplyakova"});
					}
					this.set(this.moduleCardPrintFormsCollectionName, null);
					this.set(this.moduleCardPrintFormsCollectionName, menuCollection);
					this.getCardPrintButtonVisible();
					Ext.callback(callback, scope || this);
				}, scope || this]);
			},
		}
	};
});
