define("EdlPriorities_FormPage", /**SCHEMA_DEPS*/[]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/()/**SCHEMA_ARGS*/ {
	return {
		viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"name": "Tabs",
				"values": {
					"styleType": "default",
					"mode": "tab",
					"bodyBackgroundColor": "primary-contrast-500",
					"selectedTabTitleColor": "auto",
					"tabTitleColor": "auto",
					"underlineSelectedTabColor": "auto",
					"headerBackgroundColor": "auto"
				}
			},
			{
				"operation": "merge",
				"name": "GeneralInfoTab",
				"values": {
					"type": "crt.TabContainer"
				}
			},
			{
				"operation": "remove",
				"name": "GeneralInfoTab",
				"properties": [
					"rows",
					"columns",
					"gap"
				]
			},
			{
				"operation": "insert",
				"name": "Name",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.BtcprioritiesDS_BtcName_8lpwnwj",
					"labelPosition": "auto",
					"control": "$BtcprioritiesDS_BtcName_8lpwnwj"
				},
				"parentName": "TopAreaProfileContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "Notes",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.BtcprioritiesDS_BtcNotes_bcsn8cu",
					"labelPosition": "auto",
					"control": "$BtcprioritiesDS_BtcNotes_bcsn8cu"
				},
				"parentName": "TopAreaProfileContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ExpansionPanel_xbr5bww",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ExpansionPanel_xbr5bww_title)#",
					"toggleType": "material",
					"togglePosition": "before",
					"expanded": false,
					"labelColor": "auto",
					"fullWidthHeader": false,
					"titleWidth": 20,
					"padding": {
						"top": "small",
						"bottom": "small",
						"left": "none",
						"right": "none"
					},
					"fitContent": true,
					"visible": true,
					"alignItems": "stretch"
				},
				"parentName": "GeneralInfoTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_g8kplw2",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 24px)",
					"columns": [
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": 0
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": []
				},
				"parentName": "ExpansionPanel_xbr5bww",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_os3pn38",
				"values": {
					"type": "crt.FlexContainer",
					"direction": "row",
					"gap": "none",
					"alignItems": "center",
					"items": [],
					"layoutConfig": {
						"colSpan": 1,
						"column": 1,
						"row": 1,
						"rowSpan": 1
					}
				},
				"parentName": "GridContainer_g8kplw2",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_3ke4yab",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_3ke4yab_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"GridDetail_7jrto70"
					]
				},
				"parentName": "FlexContainer_os3pn38",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_e8ng55w",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 32px)",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": 0
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": []
				},
				"parentName": "ExpansionPanel_xbr5bww",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ProductPrioritiesList",
				"values": {
					"type": "crt.DataGrid",
					"layoutConfig": {
						"colSpan": 2,
						"column": 1,
						"row": 1,
						"rowSpan": 6
					},
					"features": {
						"rows": {
							"selection": {
								"enable": true,
								"multiple": true
							}
						}
					},
					"items": "$GridDetail_7jrto70",
					"activeRow": "$GridDetail_7jrto70_ActiveRow",
					"selectionState": "$GridDetail_7jrto70_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_7jrto70_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_7jrto70DS_Id",
					"columns": [
						{
							"id": "71c4e43a-b59c-e94e-9fb7-0c2fb4bfff8f",
							"code": "GridDetail_7jrto70DS_BtcName",
							"path": "BtcName",
							"caption": "#ResourceString(GridDetail_7jrto70DS_BtcName)#",
							"dataValueType": 28,
							"width": 307.99998474121094
						},
						{
							"id": "d7f54381-f7f4-bbc6-62c6-614e02808b51",
							"code": "GridDetail_7jrto70DS_BtcMainProduct",
							"path": "BtcMainProduct",
							"caption": "#ResourceString(GridDetail_7jrto70DS_BtcMainProduct)#",
							"dataValueType": 10,
							"referenceSchemaName": "Product",
							"width": 303
						},
						{
							"id": "46e5afdd-facc-d9ca-bcbe-45910feb9b5c",
							"code": "GridDetail_7jrto70DS_BtcProductCoefficient",
							"path": "BtcProductCoefficient",
							"caption": "#ResourceString(GridDetail_7jrto70DS_BtcProductCoefficient)#",
							"dataValueType": 4,
							"width": 309.99999237060547
						}
					],
					"bulkActions": []
				},
				"parentName": "GridContainer_e8ng55w",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_7jrto70_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Delete",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_7jrto70DS",
							"filters": "$GridDetail_7jrto70 | crt.ToCollectionFilters : 'GridDetail_7jrto70' : $GridDetail_7jrto70_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_7jrto70_SelectionState"
						}
					}
				},
				"parentName": "ProductPrioritiesList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ExpansionPanel_34brddv",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ExpansionPanel_34brddv_title)#",
					"toggleType": "material",
					"togglePosition": "before",
					"expanded": false,
					"labelColor": "auto",
					"fullWidthHeader": false,
					"titleWidth": 20,
					"padding": {
						"top": "small",
						"bottom": "small",
						"left": "none",
						"right": "none"
					},
					"fitContent": true,
					"visible": true,
					"alignItems": "stretch"
				},
				"parentName": "GeneralInfoTab",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridContainer_7qghzm0",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 24px)",
					"columns": [
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": 0
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": []
				},
				"parentName": "ExpansionPanel_34brddv",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_vyp4pmn",
				"values": {
					"type": "crt.FlexContainer",
					"direction": "row",
					"gap": "none",
					"alignItems": "center",
					"items": [],
					"layoutConfig": {
						"colSpan": 1,
						"column": 1,
						"row": 1,
						"rowSpan": 1
					}
				},
				"parentName": "GridContainer_7qghzm0",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_qr0f6da",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_qr0f6da_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"GridDetail_e3i4fdd"
					]
				},
				"parentName": "FlexContainer_vyp4pmn",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_s7evpvq",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 32px)",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": 0
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": []
				},
				"parentName": "ExpansionPanel_34brddv",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "JobPrioritiesList",
				"values": {
					"type": "crt.DataGrid",
					"layoutConfig": {
						"colSpan": 2,
						"column": 1,
						"row": 1,
						"rowSpan": 6
					},
					"features": {
						"rows": {
							"selection": {
								"enable": true,
								"multiple": true
							}
						}
					},
					"items": "$GridDetail_e3i4fdd",
					"activeRow": "$GridDetail_e3i4fdd_ActiveRow",
					"selectionState": "$GridDetail_e3i4fdd_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_e3i4fdd_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_e3i4fddDS_Id",
					"columns": [
						{
							"id": "5d9ca269-a292-4618-1728-9df97ffb1ef8",
							"code": "GridDetail_e3i4fddDS_BtcName",
							"path": "BtcName",
							"caption": "#ResourceString(GridDetail_e3i4fddDS_BtcName)#",
							"dataValueType": 28
						},
						{
							"id": "0f4a37ae-93ba-8be7-16c1-053ec1a4fce3",
							"code": "GridDetail_e3i4fddDS_BtcTitle",
							"path": "BtcTitle",
							"caption": "#ResourceString(GridDetail_e3i4fddDS_BtcTitle)#",
							"dataValueType": 10,
							"referenceSchemaName": "Job"
						},
						{
							"id": "576f57d2-71ce-0b6a-f75c-b4d70f54521c",
							"code": "GridDetail_e3i4fddDS_BtcMainProduct",
							"path": "BtcMainProduct",
							"caption": "#ResourceString(GridDetail_e3i4fddDS_BtcMainProduct)#",
							"dataValueType": 10,
							"referenceSchemaName": "Product"
						},
						{
							"id": "d35342fb-b169-a155-183a-c81b074f1e10",
							"code": "GridDetail_e3i4fddDS_BtcTitleCoefficient",
							"path": "BtcTitleCoefficient",
							"caption": "#ResourceString(GridDetail_e3i4fddDS_BtcTitleCoefficient)#",
							"dataValueType": 4,
							"width": 249.99999237060547
						}
					],
					"bulkActions": []
				},
				"parentName": "GridContainer_s7evpvq",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_e3i4fdd_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Delete",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_e3i4fddDS",
							"filters": "$GridDetail_e3i4fdd | crt.ToCollectionFilters : 'GridDetail_e3i4fdd' : $GridDetail_e3i4fdd_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_e3i4fdd_SelectionState"
						}
					}
				},
				"parentName": "JobPrioritiesList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ExpansionPanel_dod75na",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ExpansionPanel_dod75na_title)#",
					"toggleType": "material",
					"togglePosition": "before",
					"expanded": false,
					"labelColor": "auto",
					"fullWidthHeader": false,
					"titleWidth": 20,
					"padding": {
						"top": "small",
						"bottom": "small",
						"left": "none",
						"right": "none"
					},
					"fitContent": true,
					"visible": true,
					"alignItems": "stretch"
				},
				"parentName": "GeneralInfoTab",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridContainer_b2o9xct",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 24px)",
					"columns": [
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": 0
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": []
				},
				"parentName": "ExpansionPanel_dod75na",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_7on3lpi",
				"values": {
					"type": "crt.FlexContainer",
					"direction": "row",
					"gap": "none",
					"alignItems": "center",
					"items": [],
					"layoutConfig": {
						"colSpan": 1,
						"column": 1,
						"row": 1,
						"rowSpan": 1
					}
				},
				"parentName": "GridContainer_b2o9xct",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_ti2d05q",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_ti2d05q_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"GridDetail_scnt3wa"
					]
				},
				"parentName": "FlexContainer_7on3lpi",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_so7aikd",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 32px)",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": 0
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": []
				},
				"parentName": "ExpansionPanel_dod75na",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "EventPrioritiesList",
				"values": {
					"type": "crt.DataGrid",
					"layoutConfig": {
						"colSpan": 2,
						"column": 1,
						"row": 1,
						"rowSpan": 6
					},
					"features": {
						"rows": {
							"selection": {
								"enable": true,
								"multiple": true
							}
						}
					},
					"items": "$GridDetail_scnt3wa",
					"activeRow": "$GridDetail_scnt3wa_ActiveRow",
					"selectionState": "$GridDetail_scnt3wa_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_scnt3wa_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_scnt3waDS_Id",
					"columns": [
						{
							"id": "ca9cc740-5504-10dc-142e-c9a38e1cc236",
							"code": "GridDetail_scnt3waDS_BtcName",
							"path": "BtcName",
							"caption": "#ResourceString(GridDetail_scnt3waDS_BtcName)#",
							"dataValueType": 28
						},
						{
							"id": "794a3c69-bd2c-bd6e-e725-273a5dac54ca",
							"code": "GridDetail_scnt3waDS_BtcMarketingEvent",
							"path": "BtcMarketingEvent",
							"caption": "#ResourceString(GridDetail_scnt3waDS_BtcMarketingEvent)#",
							"dataValueType": 10,
							"referenceSchemaName": "BtcCampaniaEventLook"
						},
						{
							"id": "709d09f8-0820-88e8-231f-21fc2604952e",
							"code": "GridDetail_scnt3waDS_BtcMainProductType",
							"path": "BtcMainProductType",
							"caption": "#ResourceString(GridDetail_scnt3waDS_BtcMainProductType)#",
							"dataValueType": 10,
							"referenceSchemaName": "BtcMainProductType"
						},
						{
							"id": "bf55d268-6a5a-0a2e-fe27-b060a5f6cae9",
							"code": "GridDetail_scnt3waDS_BtcRatio",
							"path": "BtcRatio",
							"caption": "#ResourceString(GridDetail_scnt3waDS_BtcRatio)#",
							"dataValueType": 4,
							"width": 223.99999237060547
						}
					],
					"bulkActions": []
				},
				"parentName": "GridContainer_so7aikd",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_scnt3wa_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Delete",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_scnt3waDS",
							"filters": "$GridDetail_scnt3wa | crt.ToCollectionFilters : 'GridDetail_scnt3wa' : $GridDetail_scnt3wa_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_scnt3wa_SelectionState"
						}
					}
				},
				"parentName": "EventPrioritiesList",
				"propertyName": "bulkActions",
				"index": 0
			}
		]/**SCHEMA_VIEW_CONFIG_DIFF*/,
		viewModelConfigDiff: /**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"path": [
					"attributes"
				],
				"values": {
					"BtcprioritiesDS_BtcName_8lpwnwj": {
						"modelConfig": {
							"path": "BtcprioritiesDS.BtcName"
						}
					},
					"BtcprioritiesDS_BtcNotes_bcsn8cu": {
						"modelConfig": {
							"path": "BtcprioritiesDS.BtcNotes"
						}
					},
					"GridDetail_7jrto70": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_7jrto70DS"
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_7jrto70DS_BtcName": {
									"modelConfig": {
										"path": "GridDetail_7jrto70DS.BtcName"
									}
								},
								"GridDetail_7jrto70DS_BtcMainProduct": {
									"modelConfig": {
										"path": "GridDetail_7jrto70DS.BtcMainProduct"
									}
								},
								"GridDetail_7jrto70DS_BtcProductCoefficient": {
									"modelConfig": {
										"path": "GridDetail_7jrto70DS.BtcProductCoefficient"
									}
								},
								"GridDetail_7jrto70DS_Id": {
									"modelConfig": {
										"path": "GridDetail_7jrto70DS.Id"
									}
								}
							}
						}
					},
					"GridDetail_e3i4fdd": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_e3i4fddDS"
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_e3i4fddDS_BtcName": {
									"modelConfig": {
										"path": "GridDetail_e3i4fddDS.BtcName"
									}
								},
								"GridDetail_e3i4fddDS_BtcTitle": {
									"modelConfig": {
										"path": "GridDetail_e3i4fddDS.BtcTitle"
									}
								},
								"GridDetail_e3i4fddDS_BtcMainProduct": {
									"modelConfig": {
										"path": "GridDetail_e3i4fddDS.BtcMainProduct"
									}
								},
								"GridDetail_e3i4fddDS_BtcTitleCoefficient": {
									"modelConfig": {
										"path": "GridDetail_e3i4fddDS.BtcTitleCoefficient"
									}
								},
								"GridDetail_e3i4fddDS_Id": {
									"modelConfig": {
										"path": "GridDetail_e3i4fddDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_scnt3wa": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_scnt3waDS"
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_scnt3waDS_BtcName": {
									"modelConfig": {
										"path": "GridDetail_scnt3waDS.BtcName"
									}
								},
								"GridDetail_scnt3waDS_BtcMarketingEvent": {
									"modelConfig": {
										"path": "GridDetail_scnt3waDS.BtcMarketingEvent"
									}
								},
								"GridDetail_scnt3waDS_BtcMainProductType": {
									"modelConfig": {
										"path": "GridDetail_scnt3waDS.BtcMainProductType"
									}
								},
								"GridDetail_scnt3waDS_BtcRatio": {
									"modelConfig": {
										"path": "GridDetail_scnt3waDS.BtcRatio"
									}
								},
								"GridDetail_scnt3waDS_Id": {
									"modelConfig": {
										"path": "GridDetail_scnt3waDS.Id"
									}
								}
							}
						}
					}
				}
			}
		]/**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/,
		modelConfigDiff: /**SCHEMA_MODEL_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"path": [],
				"values": {
					"dataSources": {
						"BtcprioritiesDS": {
							"type": "crt.EntityDataSource",
							"scope": "page",
							"config": {
								"entitySchemaName": "Btcpriorities"
							}
						},
						"GridDetail_7jrto70DS": {
							"type": "crt.EntityDataSource",
							"scope": "viewElement",
							"config": {
								"entitySchemaName": "BtcProductScoringConditionsDetail",
								"attributes": {
									"BtcName": {
										"path": "BtcName"
									},
									"BtcMainProduct": {
										"path": "BtcMainProduct"
									},
									"BtcProductCoefficient": {
										"path": "BtcProductCoefficient"
									}
								}
							}
						},
						"GridDetail_e3i4fddDS": {
							"type": "crt.EntityDataSource",
							"scope": "viewElement",
							"config": {
								"entitySchemaName": "BtcPositionScoringConditionsDetail",
								"attributes": {
									"BtcName": {
										"path": "BtcName"
									},
									"BtcTitle": {
										"path": "BtcTitle"
									},
									"BtcMainProduct": {
										"path": "BtcMainProduct"
									},
									"BtcTitleCoefficient": {
										"path": "BtcTitleCoefficient"
									}
								}
							}
						},
						"GridDetail_scnt3waDS": {
							"type": "crt.EntityDataSource",
							"scope": "viewElement",
							"config": {
								"entitySchemaName": "BtcScoringEvent",
								"attributes": {
									"BtcName": {
										"path": "BtcName"
									},
									"BtcMarketingEvent": {
										"path": "BtcMarketingEvent"
									},
									"BtcMainProductType": {
										"path": "BtcMainProductType"
									},
									"BtcRatio": {
										"path": "BtcRatio"
									}
								}
							}
						}
					},
					"primaryDataSourceName": "BtcprioritiesDS",
					"dependencies": {
						"GridDetail_7jrto70DS": [
							{
								"attributePath": "BtcBtcpriorities",
								"relationPath": "BtcprioritiesDS.Id"
							}
						],
						"GridDetail_e3i4fddDS": [
							{
								"attributePath": "BtcBtcpriorities",
								"relationPath": "BtcprioritiesDS.Id"
							}
						],
						"GridDetail_scnt3waDS": [
							{
								"attributePath": "BtcBtcpriorities",
								"relationPath": "BtcprioritiesDS.Id"
							}
						]
					}
				}
			}
		]/**SCHEMA_MODEL_CONFIG_DIFF*/,
		handlers: /**SCHEMA_HANDLERS*/[]/**SCHEMA_HANDLERS*/,
		converters: /**SCHEMA_CONVERTERS*/{}/**SCHEMA_CONVERTERS*/,
		validators: /**SCHEMA_VALIDATORS*/{}/**SCHEMA_VALIDATORS*/
	};
});