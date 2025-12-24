define("BtcIntegrationMapping1Page", ["ServiceHelper"], function(ServiceHelper) {
	return {
		entitySchemaName: "BtcIntegrationMapping",
		attributes: {},
		messages: {
			"BtcPullFromWithoutPagingMethod1C": {
				mode: Terrasoft.MessageMode.PTP,
				direction: Terrasoft.MessageDirectionType.SUBSCRIBE
			},
			"BtcPullFromMethod1C": {
				mode: Terrasoft.MessageMode.PTP,
				direction: Terrasoft.MessageDirectionType.SUBSCRIBE
			},
		},
		modules: /**SCHEMA_MODULES*/{}/**SCHEMA_MODULES*/,
		details: /**SCHEMA_DETAILS*/{
			"BtcIntegrationMappingQueryParameter1Detail1bed1658": {
				"schemaName": "BtcIntegrationMappingQueryParameter1Detail",
				"entitySchemaName": "BtcIntegrationMappingQueryParameter",
				"filter": {
					"detailColumn": "BtcIntegrationMapping",
					"masterColumn": "Id"
				}
			}
		}/**SCHEMA_DETAILS*/,
		businessRules: /**SCHEMA_BUSINESS_RULES*/{}/**SCHEMA_BUSINESS_RULES*/,
		methods: {
			onEntityInitialized: function(){
				this.callParent(arguments);	
				this.sandbox.subscribe("BtcPullFromMethod1C", this.pullFrom1CButton, this);
				this.sandbox.subscribe("BtcPullFromWithoutPagingMethod1C", this.pullFrom1CWithoutPagingButton, this);
			},
			pullFrom1CButton: function(){
				var isNeedSave = this.get("ShowSaveButton");
				
				if (isNeedSave) {
					var saveConfig = {
						"needPullIn1C": true
					};
					this.save(saveConfig);
				}
				else {
					this.pullFromMethod1C();
				}
			},
			onSaved: function(res, config) {
				this.callParent(arguments);
				
				var needPullIn1C = (config && config.needPullIn1C) || false;
				var needPullWithoutPagingIn1C = (config && config.needPullWithoutPagingIn1C) || false;
				
				if (needPullIn1C) {
					this.pullFromMethod1C();
				}
				if(needPullWithoutPagingIn1C){
					this.pullFromWithoutPagingMethod1C();
				}
			},
			pullFromMethod1C: function(){
				this.showBodyMask();
				var config = {
					serviceName: "BtcServiceFor1C", 
					methodName: "GetFrom1C",
					callback: function(response) {
					//.	if (response)
						this.showInformationDialog(JSON.stringify(response));
						this.hideBodyMask();
					},
					data: { Top: 200, mappingId: this.get("Id") },
					scope: this,
					timeout: 36000
				};
				ServiceHelper.callService(config);
			},
			pullFromWithoutPagingMethod1C: function(){
				this.showBodyMask();
				var config = {
					serviceName: "BtcServiceFor1C", 
					methodName: "GetFrom1C",
					callback: function(response) {
					//	if (response)
						this.showInformationDialog(JSON.stringify(response));
						this.hideBodyMask();
					},
					data: { Top: -1, mappingId: this.get("Id") },
					scope: this,
					timeout: 36000
				};
				ServiceHelper.callService(config);
			},
			pullFrom1CWithoutPagingButton: function(){
				var isNeedSave = this.get("ShowSaveButton");
				
				if (isNeedSave) {
					var saveConfig = {
						"needPullWithoutPagingIn1C": true
					};
					this.save(saveConfig);
				}
				else {
					this.pullFromWithoutPagingMethod1C();
				}
			},
			isChild: function(){
				return !Ext.isEmpty(this.get("BtcParentMapping"));
			}
		},
		dataModels: /**SCHEMA_DATA_MODELS*/{}/**SCHEMA_DATA_MODELS*/,
		diff: /**SCHEMA_DIFF*/[
			{
				"operation": "insert",
				"name": "PullFrom1CButton",
				"values": {
					"itemType": 5,
					"caption": {
						"bindTo": "Resources.Strings.PullFrom1CButtonCaption"
					},
					"style": "green",
					"click": {
						"bindTo": "pullFrom1CButton"
					}
				},
				"parentName": "LeftContainer",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "PullFrom1CWithoutPagingButton",
				"values": {
					"itemType": 5,
					"caption": {
						"bindTo": "Resources.Strings.PullFrom1CWithoutPagingButtonCaption"
					},
					"style": "green",
					"click": {
						"bindTo": "pullFrom1CWithoutPagingButton"
					}
				},
				"parentName": "LeftContainer",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "insert",
				"name": "Btc1CDocumentType66f3daea-4570-4957-939b-704b63d37563",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 3,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "Btc1CDocumentType"
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "merge",
				"name": "BtcExternalEntitya7581a6a-8afe-472d-9956-21d6b3ab0caf",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 4,
						"layoutName": "ProfileContainer"
					}
				}
			},
			{
				"operation": "merge",
				"name": "BtcIntegrationPrimarySearchField",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 5,
						"layoutName": "ProfileContainer"
					}
				}
			},
			{
				"operation": "merge",
				"name": "BtcIntegrationChildSearchFieldc336fd1e-6123-44b9-9ea8-90f2dc9774b5",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 6,
						"layoutName": "ProfileContainer"
					}
				}
			},
			{
				"operation": "insert",
				"name": "Btc1CPagingColumn3f9ddeba-2587-4226-b784-20b7423bb107",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 9,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "Btc1CPagingColumn"
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "merge",
				"name": "BtcLastSendingDatee871c64c-6ec5-4666-ba45-a0a36ecb4a91",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 8,
						"layoutName": "ProfileContainer"
					}
				}
			},
			{
				"operation": "insert",
				"name": "BtcIs1CPagingColumnInfinite2f472bbf-203a-42bb-bceb-d74f279e8b0b",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 10,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "BtcIs1CPagingColumnInfinite"
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 10
			},
			{
				"operation": "insert",
				"name": "BtcContainsGroups47222ca2-38f2-4b6c-9ccd-62f1748667ce",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 1,
						"layoutName": "Header"
					},
					"bindTo": "BtcContainsGroups"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "BtcQueryWherec99a6a33-2c45-4411-a2b2-a32e7316b04b",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 2,
						"layoutName": "Header"
					},
					"bindTo": "BtcQueryWhere",
					"enabled": true,
					"contentType": 0
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "BtcReplaceDuringSynchronisationAsChild2f342bbf-203a-42bb-bceb-d74f279e8b0b",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 2,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "BtcReplaceDuringSynchronisationAsChild",
					"visible": {
						"bindTo": "isChild"
					}
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "BtcIsPeriodicae0ff034-1efe-446b-9224-1a9daefaad15",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 3,
						"layoutName": "Header"
					},
					"bindTo": "BtcIsPeriodic"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "merge",
				"name": "BtcIsNotBackgroundfbd03f7c-5bd8-4c98-97fe-f433b19a36ce",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 4,
						"layoutName": "Header"
					}
				}
			},
			{
				"operation": "insert",
				"name": "BtcCustomQueryc99a6a33-2c45-4421-a2b2-a32e7316b04b",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 5,
						"layoutName": "Header"
					},
					"bindTo": "BtcCustomQuery",
					"enabled": true,
					"contentType": 0
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 9
			},
			{
				"operation": "merge",
				"name": "BtcDeleteRecordOnReceivinge1bb4e26-279f-4183-848e-04c8f638aa27",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 7,
						"layoutName": "Header"
					}
				}
			},
			{
				"operation": "insert",
				"name": "BtcConductIn1Cba171761-cffb-46fa-a936-0d6207ed2039",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 6,
						"layoutName": "Header"
					},
					"bindTo": "BtcConductIn1C"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 12
			},
			{
				"operation": "merge",
				"name": "BtcMacrosName714cb2e3-ca9e-4328-9a07-b183b11750bc",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 6,
						"layoutName": "Header"
					}
				}
			},
			{
				"operation": "merge",
				"name": "BtcMacrosArguments9e08e195-750c-48ff-843e-70b72409a58b",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 2,
						"column": 0,
						"row": 7,
						"layoutName": "Header"
					}
				}
			},
			{
				"operation": "insert",
				"name": "BOOLEAN711cfd95-540b-473d-9604-84335c4fd796",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 9,
						"layoutName": "Header"
					},
					"bindTo": "BtcSetDeletedIn1C",
					"enabled": true
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 15
			},
			{
				"operation": "insert",
				"name": "Tabc37af0a1TabLabel",
				"values": {
					"caption": {
						"bindTo": "Resources.Strings.Tabc37af0a1TabLabelTabCaption"
					},
					"items": [],
					"order": 1
				},
				"parentName": "Tabs",
				"propertyName": "tabs",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "BtcIntegrationMappingQueryParameter1Detail1bed1658",
				"values": {
					"itemType": 2,
					"markerValue": "added-detail"
				},
				"parentName": "Tabc37af0a1TabLabel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "merge",
				"name": "NotesAndFilesTab",
				"values": {
					"order": 2
				}
			},
			{
				"operation": "move",
				"name": "BtcOrderingColumn526cdf84-2ca6-452a-8169-361ba61c5f50",
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "move",
				"name": "BtcDeleteRecordOnSendingf2d22244-2407-4ebd-9b58-204df0cc396d",
				"parentName": "Header",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "move",
				"name": "BtcDontCreateNewRecords7860f1c7-4dce-4eeb-8290-e6e87d210559",
				"parentName": "Header",
				"propertyName": "items",
				"index": 10
			}
		]/**SCHEMA_DIFF*/
	};
});
