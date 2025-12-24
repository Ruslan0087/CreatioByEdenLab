define("BtcIntegrationMapping1Page", [], function() {
	return {
		entitySchemaName: "BtcIntegrationMapping",
		attributes: {
			"BtcIntegrationPrimarySearchField": {
				dataValueType: Terrasoft.DataValueType.LOOKUP,
				referenceSchemaName: "BtcIntegrationMappingColumn",//
				isLookup: true,
				lookupListConfig: {
					"filter": function () {
						var filter = this.Ext.create("Terrasoft.FilterGroup");
						filter.add("mainFilterGroup", this.Terrasoft.createColumnFilterWithParameter(
								this.Terrasoft.ComparisonType.EQUAL,
								"BtcIntegrationMapping", this.get("Id")));
						return filter;
					}
				}
			},
			"BtcOrderingColumn": {
				dataValueType: Terrasoft.DataValueType.LOOKUP,
				referenceSchemaName: "BtcIntegrationMappingBPMColumn",//
				isLookup: true,
				lookupListConfig: {
					"filter": function () {
						var filter = this.Ext.create("Terrasoft.FilterGroup");
						var entity = this.get("BtcBPMEntity");
						entity = entity && entity.value;
						if (entity) {
							filter.add("mainFilterGroup", this.Terrasoft.createColumnFilterWithParameter(
									this.Terrasoft.ComparisonType.EQUAL,
									"BtcIntegrationMappingBPMEntity", entity));
						}
						return filter;
					}
				}
			},
			"BtcIntegrationChildSearchField": {
				dataValueType: Terrasoft.DataValueType.LOOKUP,
				referenceSchemaName: "BtcIntegrationMappingColumn",
				isLookup: true,
				lookupListConfig: {
					"filter": function () {
						var filter = this.Ext.create("Terrasoft.FilterGroup");
						filter.add("mainFilterGroup", this.Terrasoft.createColumnFilterWithParameter(
								this.Terrasoft.ComparisonType.EQUAL,
								"BtcIntegrationMapping", this.get("Id")));
						return filter;
					}
				}
			}
		},
		modules: /**SCHEMA_MODULES*/{}/**SCHEMA_MODULES*/,
		details: /**SCHEMA_DETAILS*/{
			"Files": {
				"schemaName": "FileDetailV2",
				"entitySchemaName": "BtcIntegrationMappingFile",
				"filter": {
					"masterColumn": "Id",
					"detailColumn": "BtcIntegrationMapping"
				}
			},
			"BtcIntegrationMappingColumn1Detail866b020c": {
				"schemaName": "BtcIntegrationMappingColumn1Detail",
				"entitySchemaName": "BtcIntegrationMappingColumn",
				"filter": {
					"detailColumn": "BtcIntegrationMapping",
					"masterColumn": "Id"
				}
			},
			"BtcConditionForIntegrationMapping1Detail31afa009": {
				"schemaName": "BtcConditionForIntegrationMapping1Detail",
				"entitySchemaName": "BtcConditionForIntegrationMapping",
				"filter": {
					"detailColumn": "BtcIntegrationMapping",
					"masterColumn": "Id"
				},
				"filterMethod": "conditionForSendingDetailFilter"
			},
			"BtcConditionForIntegrationMapping1Detail7fffa32f": {
				"schemaName": "BtcConditionForIntegrationMapping2Detail",
				"entitySchemaName": "BtcConditionForIntegrationMapping",
				"filter": {
					"detailColumn": "BtcIntegrationMapping",
					"masterColumn": "Id"
				},
				"filterMethod": "conditionForReceivingDetailFilter"
			},
			"BtcChildIntegrationMappingDetail58b9a1af": {
				"schemaName": "BtcChildIntegrationMappingDetail",
				"entitySchemaName": "BtcIntegrationMapping",
				"filter": {
					"detailColumn": "BtcParentMapping",
					"masterColumn": "Id"
				}
			},
			"BtcSchema1Detail44d913f6": {
				"schemaName": "BtcConditionForIntegrationMapping3Detail",
				"entitySchemaName": "BtcConditionForIntegrationMapping",
				"filterMethod": "conditionForDeletingDetailFilter",
				"filter": {
					"detailColumn": "BtcIntegrationMapping",
					"masterColumn": "Id"
				}
			}
		}/**SCHEMA_DETAILS*/,
		businessRules: /**SCHEMA_BUSINESS_RULES*/{}/**SCHEMA_BUSINESS_RULES*/,
		methods: {
			subscribeSandboxEvents: function() {
				//
				this.callParent(arguments);
				this.sandbox.subscribe("GetBtcBPMEntity", this.getBtcBPMEntity, this);
			},
			getBtcBPMEntity: function() {
				return this.get("BtcBPMEntity") && this.get("BtcBPMEntity").value;
			},
			conditionForReceivingDetailFilter: function() {
				var filterGroup = this.conditionDetailFilter();
				filterGroup.add("BtcPurpose", Terrasoft.createColumnFilterWithParameter(
						Terrasoft.ComparisonType.EQUAL, "BtcPurpose", "f86efa18-ccf8-4896-a00d-b7ef43b4afcc")); //Для приема
				return filterGroup;
			},
			conditionForSendingDetailFilter: function() {
				var filterGroup = this.conditionDetailFilter();
				filterGroup.add("BtcPurpose", Terrasoft.createColumnFilterWithParameter(
						Terrasoft.ComparisonType.EQUAL, "BtcPurpose", "2fdabfbc-f44b-44d6-a6ae-3989c825319d")); //Для отправки
				return filterGroup;
			},
			conditionForDeletingDetailFilter: function() {
				var filterGroup = this.conditionDetailFilter();
				filterGroup.add("BtcPurpose", Terrasoft.createColumnFilterWithParameter(
						Terrasoft.ComparisonType.EQUAL, "BtcPurpose", "da1c1ce6-ec92-4fa0-a96c-b2c31ba68177")); //Для удаления
				return filterGroup;
			},
			conditionDetailFilter: function() {
				var recordId = this.get("Id");
				var filterGroup = new this.Terrasoft.createFilterGroup();
				filterGroup.add("BtcIntegrationMapping", this.Terrasoft.createColumnFilterWithParameter(
						this.Terrasoft.ComparisonType.EQUAL, "BtcIntegrationMapping", recordId));
				return filterGroup;
			},
		},
		messages: {
			"GetBtcBPMEntity": {
				"mode": Terrasoft.MessageMode.PTP,
				"direction": Terrasoft.MessageDirectionType.SUBSCRIBE
			}
		},
		dataModels: /**SCHEMA_DATA_MODELS*/{}/**SCHEMA_DATA_MODELS*/,
		diff: /**SCHEMA_DIFF*/[
			{
				"operation": "insert",
				"name": "BtcName0e0324af-7e04-4f95-b469-d2678bd0f737",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 0,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "BtcName"
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcParentMapping62ef853a-9ec1-4b75-bb50-dd5122ebc27c",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 1,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "BtcParentMapping"
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "BtcBPMEntityca2ead02-900f-4aef-87ea-1b8d50faef03",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 2,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "BtcBPMEntity"
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "BtcExternalEntitya7581a6a-8afe-472d-9956-21d6b3ab0caf",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 3,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "BtcExternalEntity"
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "BtcIntegrationPrimarySearchField",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 4,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "BtcIntegrationPrimarySearchField"
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "BtcIntegrationChildSearchFieldc336fd1e-6123-44b9-9ea8-90f2dc9774b5",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 5,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "BtcIntegrationChildSearchField"
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "BtcLastSendingDatee871c64c-6ec5-4666-ba45-a0a36ecb4a91",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 6,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "BtcLastSendingDate"
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "BtcOrderingColumn526cdf84-2ca6-452a-8169-361ba61c5f50",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 7,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "BtcOrderingColumn"
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "BtcIsForSending1e6038fa-504b-4c10-81b2-87c3e4bdaf8d",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 0,
						"layoutName": "Header"
					},
					"bindTo": "BtcIsForSending"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcIsForReceivingd12a625c-2759-4b2a-931e-aef151c68cc0",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 0,
						"layoutName": "Header"
					},
					"bindTo": "BtcIsForReceiving"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "BtcIsORDuplicateSearchf53bc8c7-5da3-4ce5-84d9-27f2b17e4761",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 1,
						"layoutName": "Header"
					},
					"bindTo": "BtcIsORDuplicateSearch"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "BtcIsNotBackgroundfbd03f7c-5bd8-4c98-97fe-f433b19a36ce",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 2,
						"layoutName": "Header"
					},
					"bindTo": "BtcIsNotBackground"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "BtcDeleteRecordOnSendingf2d22244-2407-4ebd-9b58-204df0cc396d",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 4,
						"layoutName": "Header"
					},
					"bindTo": "BtcDeleteRecordOnSending"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "BtcDeleteRecordOnReceivinge1bb4e26-279f-4183-848e-04c8f638aa27",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 4,
						"layoutName": "Header"
					},
					"bindTo": "BtcDeleteRecordOnReceiving"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "BtcDontCreateNewRecords7860f1c7-4dce-4eeb-8290-e6e87d210559",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 5,
						"layoutName": "Header"
					},
					"bindTo": "BtcDontCreateNewRecords"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "BtcMacrosName714cb2e3-ca9e-4328-9a07-b183b11750bc",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 6,
						"layoutName": "Header"
					},
					"bindTo": "BtcMacrosName"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "BtcMacrosArguments9e08e195-750c-48ff-843e-70b72409a58b",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 2,
						"column": 0,
						"row": 7,
						"layoutName": "Header"
					},
					"bindTo": "BtcMacrosArguments",
					"enabled": true,
					"contentType": 0
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "insert",
				"name": "Tab0ec7188fTabLabel",
				"values": {
					"caption": {
						"bindTo": "Resources.Strings.Tab0ec7188fTabLabelTabCaption"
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
				"name": "BtcIntegrationMappingColumn1Detail866b020c",
				"values": {
					"itemType": 2,
					"markerValue": "added-detail"
				},
				"parentName": "Tab0ec7188fTabLabel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcConditionForIntegrationMapping1Detail31afa009",
				"values": {
					"itemType": 2,
					"markerValue": "added-detail"
				},
				"parentName": "Tab0ec7188fTabLabel",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "BtcConditionForIntegrationMapping1Detail7fffa32f",
				"values": {
					"itemType": 2,
					"markerValue": "added-detail"
				},
				"parentName": "Tab0ec7188fTabLabel",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "BtcSchema1Detail44d913f6",
				"values": {
					"itemType": 2,
					"markerValue": "added-detail"
				},
				"parentName": "Tab0ec7188fTabLabel",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "BtcChildIntegrationMappingDetail58b9a1af",
				"values": {
					"itemType": 2,
					"markerValue": "added-detail"
				},
				"parentName": "Tab0ec7188fTabLabel",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "NotesAndFilesTab",
				"values": {
					"caption": {
						"bindTo": "Resources.Strings.NotesAndFilesTabCaption"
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
				"name": "Files",
				"values": {
					"itemType": 2
				},
				"parentName": "NotesAndFilesTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "NotesControlGroup",
				"values": {
					"itemType": 15,
					"caption": {
						"bindTo": "Resources.Strings.NotesGroupCaption"
					},
					"items": []
				},
				"parentName": "NotesAndFilesTab",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "Notes",
				"values": {
					"bindTo": "BtcNotes",
					"dataValueType": 1,
					"contentType": 4,
					"layout": {
						"column": 0,
						"row": 0,
						"colSpan": 24
					},
					"labelConfig": {
						"visible": false
					},
					"controlConfig": {
						"imageLoaded": {
							"bindTo": "insertImagesToNotes"
						},
						"images": {
							"bindTo": "NotesImagesCollection"
						}
					}
				},
				"parentName": "NotesControlGroup",
				"propertyName": "items",
				"index": 0
			}
		]/**SCHEMA_DIFF*/
	};
});
