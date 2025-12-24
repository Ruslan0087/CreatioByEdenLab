define("EdlMcferCampaign_ListPage", /**SCHEMA_DEPS*/[]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/()/**SCHEMA_ARGS*/ {
	return {
		viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"name": "MenuItem_ImportFromExcel",
				"values": {
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "BtcMcferCampaign"
						}
					}
				}
			},
			{
				"operation": "merge",
				"name": "FolderTree",
				"values": {
					"sourceSchemaName": "BtcMcferCampaignFolder",
					"rootSchemaName": "BtcMcferCampaign"
				}
			},
			{
				"operation": "merge",
				"name": "DataTable",
				"values": {
					"columns": [
						{
							"id": "f252f581-0ccf-44ac-b7c9-c00df2ad9919",
							"code": "PDS_BtcName",
							"caption": "#ResourceString(PDS_BtcName)#",
							"dataValueType": 1,
							"width": 421
						},
						{
							"id": "57aad571-f29d-f0c3-87b5-6d6db3a493ff",
							"code": "PDS_BtcCampaniaStage",
							"path": "BtcCampaniaStage",
							"caption": "#ResourceString(PDS_BtcCampaniaStage)#",
							"dataValueType": 10,
							"referenceSchemaName": "BtcCampaniaStageLook"
						},
						{
							"id": "2b94dde6-cdeb-9a42-35b2-1acbf9a1b2da",
							"code": "PDS_BtcPriority",
							"path": "BtcPriority",
							"caption": "#ResourceString(PDS_BtcPriority)#",
							"dataValueType": 10,
							"referenceSchemaName": "BtcBtcPriorityLook"
						}
					],
					"features": {
						"rows": {
							"selection": {
								"enable": true,
								"multiple": true
							}
						},
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					},
					"visible": true,
					"fitContent": true
				}
			}
		]/**SCHEMA_VIEW_CONFIG_DIFF*/,
		viewModelConfigDiff: /**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"path": [
					"attributes",
					"Items",
					"viewModelConfig",
					"attributes"
				],
				"values": {
					"PDS_BtcName": {
						"modelConfig": {
							"path": "PDS.BtcName"
						}
					},
					"PDS_BtcCampaniaStage": {
						"modelConfig": {
							"path": "PDS.BtcCampaniaStage"
						}
					},
					"PDS_BtcPriority": {
						"modelConfig": {
							"path": "PDS.BtcPriority"
						}
					}
				}
			}
		]/**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/,
		modelConfigDiff: /**SCHEMA_MODEL_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"path": [
					"dataSources",
					"PDS",
					"config"
				],
				"values": {
					"entitySchemaName": "BtcMcferCampaign",
					"attributes": {
						"BtcName": {
							"path": "BtcName"
						},
						"BtcCampaniaStage": {
							"path": "BtcCampaniaStage"
						},
						"BtcPriority": {
							"path": "BtcPriority"
						}
					}
				}
			}
		]/**SCHEMA_MODEL_CONFIG_DIFF*/,
		handlers: /**SCHEMA_HANDLERS*/[]/**SCHEMA_HANDLERS*/,
		converters: /**SCHEMA_CONVERTERS*/{}/**SCHEMA_CONVERTERS*/,
		validators: /**SCHEMA_VALIDATORS*/{}/**SCHEMA_VALIDATORS*/
	};
});