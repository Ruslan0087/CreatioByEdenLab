define("AccountPageV2", ["AccountPageV2Resources", "ServiceHelper"], function(resources, ServiceHelper) {
	return {
		entitySchemaName: "Account",
		messages: {
			"BtcStartYouScoreTest": {
				mode: Terrasoft.MessageMode.PTP,
				direction: Terrasoft.MessageDirectionType.SUBSCRIBE
			},
			"PublishEDRPOU": {
                mode: Terrasoft.MessageMode.PTP,
                direction: Terrasoft.MessageDirectionType.SUBSCRIBE
            },
			"ReloadEntity": {
                mode: Terrasoft.MessageMode.PTP,
                direction: Terrasoft.MessageDirectionType.SUBSCRIBE
            },
		},
		attributes: {
            "BtcIsEDRPOUFilled":{
                dataValueType: Terrasoft.DataValueType.BOOL,
                dependencies: [
					{
						"columns": ["BtcEDRPOUCode"],
						methodName: "btcIsEDRPOUFilled",
					}
				],
            }
        },
		modules: /**SCHEMA_MODULES*/{}/**SCHEMA_MODULES*/,
		details: /**SCHEMA_DETAILS*/{
			"BtcExpressAnalysisResultsDetail": {
				"schemaName": "BtcSchema5df195a9Detail",
				"entitySchemaName": "BtcExpressAnalysisResults",
				"filter": {
					"detailColumn": "BtcAccount",
					"masterColumn": "Id"
				}
			},
			"BtcExpressAnalysisAggressorResultsDetail": {
				"schemaName": "BtcSchemaa2646c51Detail",
				"entitySchemaName": "BtcExpressAnalysisAggressorResults",
				"filter": {
					"detailColumn": "BtcAccount",
					"masterColumn": "Id"
				}
			},
			"BtcAccountNumberEmployeesDetail": {
				"schemaName": "BtcSchema24a1074aDetail",
				"entitySchemaName": "BtcAccountNumberEmployees",
				"filter": {
					"detailColumn": "BtcAccount",
					"masterColumn": "Id"
				}
			}
		}/**SCHEMA_DETAILS*/,
		businessRules: /**SCHEMA_BUSINESS_RULES*/{}/**SCHEMA_BUSINESS_RULES*/,
		methods: {
			init: function() {
				this.callParent(arguments);
				this.sandbox.subscribe("BtcStartYouScoreTest", this.btcOnBtcYouscoreButtonClick, this);
				this.publishPropertyValueToSection('BtcIsEDRPOUFilled', this.btcIsEDRPOUFilled());
				this.sandbox.subscribe('ReloadEntity', this.btcReloadEntity());
				this.on("change:BtcEDRPOUCode", function(model, value) {
					this.publishPropertyValueToSection("BtcIsEDRPOUFilled", this.btcIsEDRPOUFilled());
				}, this);
			},
			getActions: function() {
				var actionMenuItems = this.callParent(arguments);
				actionMenuItems.add("ExpressAnalysis", this.getButtonMenuItem({
					"Caption": resources.localizableStrings.BtcExpressAnalysis,
					"Enabled": true,
					"Tag":  "btcExpressAnalysis"
				}));
				actionMenuItems.add("ExpressAnalysisAggressor", this.getButtonMenuItem({
					"Caption": resources.localizableStrings.BtcExpressAnalysisAggressor,
					"Enabled": true,
					"Tag":  "btcExpressAnalysisAggressor"
				}));
				return actionMenuItems;
			},
			btcReloadEntity: function()
			{
				this.reloadEntity();
			},
			getBtcResultAggressorOnYouControlLink: function()
			{
				return this.getLink(this.get("BtcResultAggressorOnYouControl"));
			},
			getBtcExpressAnalysisUrlLink: function()
			{
				return this.getLink(this.get("BtcExpressAnalysisUrl"));
			},
			onBtcResultAggressorOnYouControlLinkClick: function()
			{
				var value = this.get("BtcResultAggressorOnYouControl");
    			if (!Ext.isEmpty(value)) {
    			    window.open(value, "_blank");
    			}
    			return false;
			},
        	onBtcExpressAnalysisUrlLinkClick: function()
			{
				var value = this.get("BtcExpressAnalysisUrl");
    			if (!Ext.isEmpty(value)) {
    			    window.open(value, "_blank");
    			}
    			return false;
			},
			getLink: function(value) {
    		    if (Terrasoft.isUrl(value)) {
    		        return {
    		            url: value,
    		            caption: value
    		        };
    		    }
    		},
			btcExpressAnalysis: function(){
				var accountId = this.get("Id");
				var serviceData = {
					accountId: accountId
				};
				/* Вызов метода сервиса. */
				ServiceHelper.callService("BtcYouScoreService", "ExpressAnalysisByEDRPOU",
					function(response) {
						var result = response.ExpressAnalysisByEDRPOUResult;
						/* Отображение результата выполнения метода сервиса во всплывающем окне. */
						this.showInformationDialog(result);
						this.btcReloadEntity();
					}, serviceData, this);
			},
			btcExpressAnalysisAggressor: function(){
				var accountId = this.get("Id");
				var serviceData = {
					accountId: accountId
				};
				/* Вызов метода сервиса. */
				ServiceHelper.callService("BtcYouScoreService", "ExpressAnalysisAggressorByEDRPOU",
					function(response) {
						var result = response.ExpressAnalysisAggressorByEDRPOUResult;
						/* Отображение результата выполнения метода сервиса во всплывающем окне. */
						this.showInformationDialog(result);
						this.btcReloadEntity();
					}, serviceData, this);
			},
            btcIsEDRPOUFilled: function(){
                var btcEDRPOUCode = this.get("BtcEDRPOUCode")||"";
                if(btcEDRPOUCode != ""&& btcEDRPOUCode)
                {
                    return true;
                }
                return false;
            },
            btcOnBtcYouscoreButtonClick: function(){
                var accountId = this.get("Id");
				var serviceData = {
					accountId: accountId
				};
				/* Вызов метода сервиса. */
				ServiceHelper.callService("BtcYouScoreService", "CheckAccountByEDRPOU",
					function(response) {
						var result = response.CheckAccountByEDRPOUResult;
						/* Отображение результата выполнения метода сервиса во всплывающем окне. */
						this.showInformationDialog(result);
						this.btcReloadEntity();
					}, serviceData, this);
            }
        },
		dataModels: /**SCHEMA_DATA_MODELS*/{}/**SCHEMA_DATA_MODELS*/,
		diff: /**SCHEMA_DIFF*/[
			{
				"operation": "insert",
				"name": "BtcYouscoreButton",
				"values": {
					"itemType": 5,
					"caption": {
						"bindTo": "Resources.Strings.BtcYouscoreButtonCaption"
					},
					"style": "green",
					"click": {
						"bindTo": "btcOnBtcYouscoreButtonClick"
					}
				},
				"parentName": "ActionButtonsContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "merge",
				"name": "AccountPhotoContainer",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 0
					}
				}
			},
			{
				"operation": "merge",
				"name": "AccountName",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 1
					}
				}
			},
			{
				"operation": "merge",
				"name": "AccountType",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 2
					}
				}
			},
			{
				"operation": "merge",
				"name": "AccountOwner",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 3
					}
				}
			},
			{
				"operation": "merge",
				"name": "AccountWeb",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 4
					}
				}
			},
			{
				"operation": "merge",
				"name": "AccountPhone",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 5
					}
				}
			},
			{
				"operation": "merge",
				"name": "NewAccountCategory",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 6
					}
				}
			},
			{
				"operation": "merge",
				"name": "AccountIndustry",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 7
					}
				}
			},
			{
				"operation": "insert",
				"name": "YouControlLabel",
				"values": {
					"caption": {
						"bindTo": "Resources.Strings.YouControlLabelTabCaption"
					},
					"items": [],
					"order": 0
				},
				"parentName": "Tabs",
				"propertyName": "tabs",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "YouControlLabelGroupe761c1de",
				"values": {
					"caption": {
						"bindTo": "Resources.Strings.YouControlLabelGroupe761c1deGroupCaption"
					},
					"itemType": 15,
					"markerValue": "added-group",
					"items": []
				},
				"parentName": "YouControlLabel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "YouControlLabelGridLayout9c3e8559",
				"values": {
					"itemType": 0,
					"items": []
				},
				"parentName": "YouControlLabelGroupe761c1de",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcEDRPOUCode18d0f7f0-8c05-4c34-9143-f3e5134f6b03",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 0,
						"layoutName": "YouControlLabelGridLayout9c3e8559"
					},
					"bindTo": "BtcEDRPOUCode"
				},
				"parentName": "YouControlLabelGridLayout9c3e8559",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcFullName5281d295-fe43-4c51-9a3c-885b903a4dcc",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 0,
						"layoutName": "YouControlLabelGridLayout9c3e8559"
					},
					"bindTo": "BtcFullName"
				},
				"parentName": "YouControlLabelGridLayout9c3e8559",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "Addressb1ec754f-a52b-4361-81b7-d94ccf481e17",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 1,
						"layoutName": "YouControlLabelGridLayout9c3e8559"
					},
					"bindTo": "Address"
				},
				"parentName": "YouControlLabelGridLayout9c3e8559",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "BtcNameContactPerson88461736-63a3-4adf-aa64-3da72e803cb0",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 1,
						"layoutName": "YouControlLabelGridLayout9c3e8559"
					},
					"bindTo": "BtcNameContactPerson"
				},
				"parentName": "YouControlLabelGridLayout9c3e8559",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "STRING6470a63b-0493-4ad5-b265-51fc287397a9",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 2,
						"layoutName": "YouControlLabelGridLayout9c3e8559"
					},
					"bindTo": "BtcStatus",
					"enabled": true
				},
				"parentName": "YouControlLabelGridLayout9c3e8559",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "DATETIME377c285b-01a2-4651-b659-45135fd53fcc",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 2,
						"layoutName": "YouControlLabelGridLayout9c3e8559"
					},
					"bindTo": "BtcActualDate",
					"enabled": true
				},
				"parentName": "YouControlLabelGridLayout9c3e8559",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "BtcEnglishFullName4a8012f7-01af-4686-b29c-5cd36db81f4a",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 5,
						"layoutName": "YouControlLabelGridLayout9c3e8559"
					},
					"bindTo": "BtcEnglishFullName"
				},
				"parentName": "YouControlLabelGridLayout9c3e8559",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "BtcEnglishShortNamee496ed38-0ebf-4555-9788-4a2832ce12e7",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 5,
						"layoutName": "YouControlLabelGridLayout9c3e8559"
					},
					"bindTo": "BtcEnglishShortName"
				},
				"parentName": "YouControlLabelGridLayout9c3e8559",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "BtcLegalFormLookup2b649403-9673-4f09-b042-45c06f390faf",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 3,
						"layoutName": "YouControlLabelGridLayout9c3e8559"
					},
					"bindTo": "BtcLegalFormLookup"
				},
				"parentName": "YouControlLabelGridLayout9c3e8559",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "insert",
				"name": "BtcTypesPersonLookup5e890168-7225-406f-9a66-70479ac63428",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 3,
						"layoutName": "YouControlLabelGridLayout9c3e8559"
					},
					"bindTo": "BtcTypesPersonLookup"
				},
				"parentName": "YouControlLabelGridLayout9c3e8559",
				"propertyName": "items",
				"index": 9
			},
			{
				"operation": "insert",
				"name": "BtcCodePDVce8a4748-3451-4632-a13d-22ae486644a7",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 4,
						"layoutName": "YouControlLabelGridLayout9c3e8559"
					},
					"bindTo": "BtcCodePDV"
				},
				"parentName": "YouControlLabelGridLayout9c3e8559",
				"propertyName": "items",
				"index": 10
			},
			{
				"operation": "insert",
				"name": "BtcPayerPDVfd1f6fad-5446-4e18-8060-2af50106089e",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 4,
						"layoutName": "YouControlLabelGridLayout9c3e8559"
					},
					"bindTo": "BtcPayerPDV"
				},
				"parentName": "YouControlLabelGridLayout9c3e8559",
				"propertyName": "items",
				"index": 11
			},
			{
				"operation": "insert",
				"name": "BtcUpdateInformationDate34244ec9-5757-4dd0-9a88-57c70774e3d7",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 6,
						"layoutName": "YouControlLabelGridLayout9c3e8559"
					},
					"bindTo": "BtcUpdateInformationDate"
				},
				"parentName": "YouControlLabelGridLayout9c3e8559",
				"propertyName": "items",
				"index": 12
			},
			{
				"operation": "insert",
				"name": "YouControlExpressAnalysisData",
				"values": {
					"caption": {
						"bindTo": "Resources.Strings.YouControlExpressAnalysisDataGroupCaption"
					},
					"itemType": 15,
					"markerValue": "added-group",
					"items": []
				},
				"parentName": "YouControlLabel",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "YouControlLabelGridLayout26a8b9a0",
				"values": {
					"itemType": 0,
					"items": []
				},
				"parentName": "YouControlExpressAnalysisData",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcExpressAnalysisActualDate1963a471-525f-425f-881b-c080e1375dbf",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 0,
						"layoutName": "YouControlLabelGridLayout26a8b9a0"
					},
					"bindTo": "BtcExpressAnalysisActualDate",
					"enabled": true
				},
				"parentName": "YouControlLabelGridLayout26a8b9a0",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "STRING1411a0bd-20b4-46d1-a0ef-df1f95ee23b4",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 0,
						"layoutName": "YouControlLabelGridLayout26a8b9a0"
					},
					"bindTo": "BtcExpressAnalysisIndex",
					"enabled": true
				},
				"parentName": "YouControlLabelGridLayout26a8b9a0",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "STRING9760b682-a803-4c45-af56-1c29abd4ed75",
				"values": {
					"showValueAsLink": true,
					"controlConfig": {
						"enabled": true,
						"href": {
							"bindTo": "getBtcExpressAnalysisUrlLink"
						},
						"linkclick": {
							"bindTo": "onBtcExpressAnalysisUrlLinkClick"
						}
					},
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 1,
						"layoutName": "YouControlLabelGridLayout26a8b9a0"
					},
					"bindTo": "BtcExpressAnalysisUrl",
					"enabled": true
				},
				"parentName": "YouControlLabelGridLayout26a8b9a0",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "INTEGER2fdb109c-fd64-40ab-98e9-7fcb1e26a904",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 1,
						"layoutName": "YouControlLabelGridLayout26a8b9a0"
					},
					"bindTo": "BtcTotalMaxCaution",
					"enabled": true
				},
				"parentName": "YouControlLabelGridLayout26a8b9a0",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "INTEGERebec853c-ba5d-43b6-84af-3f704aa086d8",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 2,
						"layoutName": "YouControlLabelGridLayout26a8b9a0"
					},
					"bindTo": "BtcTotalAverageCaution",
					"enabled": true
				},
				"parentName": "YouControlLabelGridLayout26a8b9a0",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "BtcExpressAnalysisResultsDetail",
				"values": {
					"itemType": 2,
					"markerValue": "added-detail"
				},
				"parentName": "YouControlLabel",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "YouControlLabelAggressor",
				"values": {
					"caption": {
						"bindTo": "Resources.Strings.YouControlLabelAggressorGroupCaption"
					},
					"itemType": 15,
					"markerValue": "added-group",
					"items": []
				},
				"parentName": "YouControlLabel",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "YouControlLabelGridLayoutc9d37ab7",
				"values": {
					"itemType": 0,
					"items": []
				},
				"parentName": "YouControlLabelAggressor",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "DATETIME876c0150-62e8-4428-a6f4-8720a82aef4d",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 0,
						"layoutName": "YouControlLabelGridLayoutc9d37ab7"
					},
					"bindTo": "BtcCheckDate",
					"enabled": true
				},
				"parentName": "YouControlLabelGridLayoutc9d37ab7",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "STRING28eb9e40-8d8e-43e3-b4fb-677f6ffa6e07",
				"values": {
					"showValueAsLink": true,
					"controlConfig": {
						"enabled": true,
						"href": {
							"bindTo": "getBtcResultAggressorOnYouControlLink"
						},
						"linkclick": {
							"bindTo": "onBtcResultAggressorOnYouControlLinkClick"
						}
					},
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 0,
						"layoutName": "YouControlLabelGridLayoutc9d37ab7"
					},
					"bindTo": "BtcResultAggressorOnYouControl",
					"enabled": true
				},
				"parentName": "YouControlLabelGridLayoutc9d37ab7",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "INTEGER562b7fa2-abd3-4927-ac95-5f17d84e7578",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 1,
						"layoutName": "YouControlLabelGridLayoutc9d37ab7"
					},
					"bindTo": "BtcNumberSuspiciousFactors",
					"enabled": true
				},
				"parentName": "YouControlLabelGridLayoutc9d37ab7",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "INTEGER32bbf1c9-0616-4fa5-8497-7d09ab787755",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 1,
						"layoutName": "YouControlLabelGridLayoutc9d37ab7"
					},
					"bindTo": "BtcNumImportantFactors",
					"enabled": true
				},
				"parentName": "YouControlLabelGridLayoutc9d37ab7",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "BtcExpressAnalysisAggressorResultsDetail",
				"values": {
					"itemType": 2,
					"markerValue": "added-detail"
				},
				"parentName": "YouControlLabel",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "BtcAccountNumberEmployeesDetail",
				"values": {
					"itemType": 2,
					"markerValue": "added-detail"
				},
				"parentName": "YouControlLabel",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "merge",
				"name": "AccountPageGeneralTabContainer",
				"values": {
					"order": 1
				}
			},
			{
				"operation": "merge",
				"name": "AlternativeName",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 0
					}
				}
			},
			{
				"operation": "merge",
				"name": "Code",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 0
					}
				}
			},
			{
				"operation": "merge",
				"name": "EmployeesNumber",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 0
					}
				}
			},
			{
				"operation": "merge",
				"name": "Ownership",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 0
					}
				}
			},
			{
				"operation": "merge",
				"name": "AnnualRevenue",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 1
					}
				}
			},
			{
				"operation": "merge",
				"name": "ContactsAndStructureTabContainer",
				"values": {
					"order": 2
				}
			},
			{
				"operation": "merge",
				"name": "RelationshipTabContainer",
				"values": {
					"order": 3
				}
			},
			{
				"operation": "merge",
				"name": "HistoryTabContainer",
				"values": {
					"order": 4
				}
			},
			{
				"operation": "merge",
				"name": "NotesTabContainer",
				"values": {
					"order": 5
				}
			},
			{
				"operation": "insert",
				"name": "BtcEDRPOUCodeb6f243ff-d7b1-4a3a-aa97-9b6ed24cab3b",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 1,
						"layoutName": "AccountPageGeneralInfoBlock"
					},
					"bindTo": "BtcEDRPOUCode",
					"enabled": true
				},
				"index": 1
			},
			{
				"operation": "insert",
				"name": "Address43ffe4f9-66e5-49ac-a33c-f5ddcace8f66",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 2,
						"layoutName": "AccountPageGeneralInfoBlock"
					},
					"bindTo": "Address"
				},
				"index": 2
			},
			{
				"operation": "insert",
				"name": "STRING61998b9a-4cf1-428b-9db1-c1f06d260b98",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 1,
						"layoutName": "AccountPageGeneralInfoBlock"
					},
					"bindTo": "BtcNameContactPerson",
					"enabled": true
				},
				"index": 3
			}
		]/**SCHEMA_DIFF*/
	};
});
