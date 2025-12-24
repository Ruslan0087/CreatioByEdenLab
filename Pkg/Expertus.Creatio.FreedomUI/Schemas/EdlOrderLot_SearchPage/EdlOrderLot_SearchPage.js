define("EdlOrderLot_SearchPage", /**SCHEMA_DEPS*/["@expertus"]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/(expertus)/**SCHEMA_ARGS*/ {
	return {
		viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
			{
				"operation": "remove",
				"name": "SaveButton"
			},
			{
				"operation": "remove",
				"name": "CancelButton"
			},
			{
				"operation": "remove",
				"name": "CloseButton"
			},
			{
				"operation": "remove",
				"name": "SetRecordRightsButton"
			},
			{
				"operation": "merge",
				"name": "TagSelect",
				"values": {
					"tagInRecordSourceSchemaName": "TagInRecord"
				}
			},
			{
				"operation": "merge",
				"name": "MainContainer",
				"values": {
					"direction": "row",
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"alignItems": "stretch",
					"justifyContent": "start",
					"gap": "none",
					"wrap": "nowrap"
				}
			},
			{
				"operation": "remove",
				"name": "CardContentWrapper"
			},
			{
				"operation": "remove",
				"name": "TopAreaProfileContainer"
			},
			{
				"operation": "insert",
				"name": "AddToOrderButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(Button_n8oxrtj_caption)#",
					"color": "primary",
					"disabled": false,
					"size": "large",
					"iconPosition": "only-text",
					"visible": true,
					"menuItems": [],
					"clickMode": "menu"
				},
				"parentName": "ActionButtonsContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "AddSelectedToOrderButton",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(MenuItem_rafh77w_caption)#",
					"visible": true,
					"clicked": {
						"request": "edl.AddSelectedToOrderButtonClickedRequest"
					}
				},
				"parentName": "AddToOrderButton",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "AddFilterToOrder",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(MenuItem_jks8om7_caption)#",
					"visible": true,
					"clicked": {
						"request": "edl.AddFilterToOrderButtonClickedRequest"
					}
				},
				"parentName": "AddToOrderButton",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "FolderTreeActions",
				"values": {
					"type": "crt.FolderTreeActions",
					"caption": "#ResourceString(FolderTreeActions_caption)#",
					"folderTree": "FolderTree"
				},
				"parentName": "CardToolsContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "LotsSearchButton",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(LotsSearchButton_placeholder)#",
					"_filterOptions": {
						"expose": [
							{
								"attribute": "LotsSearchButton_DataGrid_Lots",
								"converters": [
									{
										"converter": "crt.SearchFilterAttributeConverter",
										"args": [
											"DataGrid_Lots"
										]
									}
								]
							}
						],
						"from": [
							"LotsSearchButton_SearchValue",
							"LotsSearchButton_FilteredColumnsGroups"
						]
					}
				},
				"parentName": "CardToolsContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "FolderTreeFlexContainer",
				"values": {
					"type": "crt.FlexContainer",
					"direction": "column",
					"items": [],
					"fitContent": true,
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"alignItems": "stretch",
					"justifyContent": "start",
					"gap": "small",
					"wrap": "nowrap"
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FolderTree",
				"values": {
					"type": "crt.FolderTree",
					"caption": "#ResourceString(FolderTree_caption)#",
					"sourceSchemaName": "BtcLotFolder",
					"_filterOptions": {
						"expose": [
							{
								"attribute": "FolderTree_active_folder_filter",
								"converters": [
									{
										"converter": "crt.FolderTreeActiveFilterAttributeConverter",
										"args": []
									}
								]
							}
						],
						"from": [
							"FolderTree_active_folder_folder_tree_id",
							"FolderTree_active_folder_filter_data"
						]
					},
					"borderRadius": "medium",
					"rootSchemaName": "BtcLot",
					"layoutConfig": {
						"height": 1058.984375
					}
				},
				"parentName": "FolderTreeFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "LotFlexContainer",
				"values": {
					"type": "crt.FlexContainer",
					"direction": "column",
					"items": [],
					"fitContent": true,
					"visible": true,
					"color": "primary",
					"borderRadius": "medium",
					"padding": {
						"top": "medium",
						"right": "medium",
						"bottom": "medium",
						"left": "medium"
					},
					"alignItems": "stretch",
					"justifyContent": "start",
					"gap": "small",
					"wrap": "nowrap"
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "LotGridContainer",
				"values": {
					"type": "crt.GridContainer",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"rows": "minmax(max-content, 32px)",
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"items": [],
					"fitContent": true,
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"alignItems": "stretch"
				},
				"parentName": "LotFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "LotsList",
				"values": {
					"type": "crt.DataGrid",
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
					"items": "$DataGrid_Lots",
					"activeRow": "$DataGrid_Lots_ActiveRow",
					"selectionState": "$DataGrid_Lots_SelectionState",
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "LotsDS_Id",
					"columns": [
						{
							"id": "bf0834cc-408a-241a-7e4a-2ff0ffa02fa8",
							"code": "LotsDS_BtcLotName",
							"caption": "#ResourceString(LotsDS_BtcLotName)#",
							"dataValueType": 28,
							"width": 896.9999847412109
						},
						{
							"id": "d740a5fe-e8de-0234-a0fe-4d916313f3a8",
							"code": "LotsDS_BtcLotType",
							"path": "BtcLotType",
							"caption": "#ResourceString(LotsDS_BtcLotType)#",
							"dataValueType": 10,
							"referenceSchemaName": "BtcPriceType",
							"width": 328
						}
					],
					"placeholder": false,
					"bulkActions": [],
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 2,
						"rowSpan": 1
					}
				},
				"parentName": "LotGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ProductInLotGridContainer",
				"values": {
					"type": "crt.GridContainer",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"rows": "minmax(max-content, 32px)",
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"items": [],
					"fitContent": true,
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"alignItems": "stretch"
				},
				"parentName": "LotFlexContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "Products_Label",
				"values": {
					"type": "crt.Label",
					"caption": "#MacrosTemplateString(#ResourceString(Label_u4rduwp_caption)#)#",
					"labelType": "headline-2",
					"labelThickness": "bold",
					"labelEllipsis": false,
					"labelColor": "auto",
					"labelBackgroundColor": "transparent",
					"labelTextAlign": "start",
					"visible": true,
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "ProductInLotGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "LotProductsList",
				"values": {
					"type": "crt.DataGrid",
					"features": {
						"rows": {
							"selection": false
						},
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					},
					"items": "$DataGrid_Products",
					"activeRow": "$DataGrid_Products_ActiveRow",
					"selectionState": "$DataGrid_Products_SelectionState",
					"_selectionOptions": {
						"attribute": "DataGrid_Products_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "DataGrid_ProductsDS_Id",
					"columns": [
						{
							"id": "8f0154e3-9d65-0876-a17c-0271bd33332c",
							"code": "DataGrid_ProductsDS_BtcNomenclature",
							"caption": "#ResourceString(DataGrid_ProductsDS_BtcNomenclature)#",
							"dataValueType": 10,
							"width": 220.99609375,
							"sticky": true
						},
						{
							"id": "219dccdd-bc0c-f98e-9ce2-b8055925545e",
							"code": "DataGrid_ProductsDS_BtcOldPrice",
							"caption": "#ResourceString(DataGrid_ProductsDS_BtcOldPrice)#",
							"dataValueType": 32,
							"width": 138.994140625
						},
						{
							"id": "10deca9a-4cad-2078-d3d6-4b4ec497e7de",
							"code": "DataGrid_ProductsDS_BtcDiscountPercentage",
							"caption": "#ResourceString(DataGrid_ProductsDS_BtcDiscountPercentage)#",
							"dataValueType": 4,
							"width": 133.994140625
						},
						{
							"id": "a87fa209-8471-8c8a-6bdf-ad6c977c422a",
							"code": "DataGrid_ProductsDS_BtcDiscountSum",
							"caption": "#ResourceString(DataGrid_ProductsDS_BtcDiscountSum)#",
							"dataValueType": 32,
							"width": 139.994140625
						},
						{
							"id": "528d09e5-543d-d4b1-bc2c-4aaa9a4dd126",
							"code": "DataGrid_ProductsDS_BtcNacinca1",
							"caption": "#ResourceString(DataGrid_ProductsDS_BtcNacinca1)#",
							"dataValueType": 4,
							"width": 123.994140625
						},
						{
							"id": "10fec248-f8b6-5e49-4196-d3682596572b",
							"code": "DataGrid_ProductsDS_BtcNacinca2",
							"path": "BtcNacinca2",
							"caption": "#ResourceString(DataGrid_ProductsDS_BtcNacinca2)#",
							"dataValueType": 32,
							"width": 151.99999237060547
						},
						{
							"id": "70cb6618-fdc7-b22e-bfb7-0d93acaf6bc2",
							"code": "DataGrid_ProductsDS_BtcPDV",
							"path": "BtcPDV",
							"caption": "#ResourceString(DataGrid_ProductsDS_BtcPDV)#",
							"dataValueType": 10,
							"referenceSchemaName": "BtcVAT",
							"width": 181
						},
						{
							"id": "e1911654-ab43-e4b5-b0b6-a9eaf2428281",
							"code": "DataGrid_ProductsDS_BtcSumPDV",
							"path": "BtcSumPDV",
							"caption": "#ResourceString(DataGrid_ProductsDS_BtcSumPDV)#",
							"dataValueType": 32
						},
						{
							"id": "2859b0a2-f6d5-831b-2396-898165e5a34e",
							"code": "DataGrid_ProductsDS_BtcPriceWithPDV",
							"path": "BtcPriceWithPDV",
							"caption": "#ResourceString(DataGrid_ProductsDS_BtcPriceWithPDV)#",
							"dataValueType": 32,
							"width": 140.99999237060547
						},
						{
							"id": "25a59801-16aa-c4dd-56cd-1ac2cf01f6fc",
							"code": "DataGrid_ProductsDS_BtcPeriod",
							"path": "BtcPeriod",
							"caption": "#ResourceString(DataGrid_ProductsDS_BtcPeriod)#",
							"dataValueType": 4
						},
						{
							"id": "de50d978-0d33-9cfd-f4c1-567a6e3032e2",
							"code": "DataGrid_ProductsDS_BtcPeriodPlus",
							"path": "BtcPeriodPlus",
							"caption": "#ResourceString(DataGrid_ProductsDS_BtcPeriodPlus)#",
							"dataValueType": 4
						},
						{
							"id": "2a743552-092b-424f-d7ce-84e1cc230271",
							"code": "DataGrid_ProductsDS_BtcInterval",
							"path": "BtcInterval",
							"caption": "#ResourceString(DataGrid_ProductsDS_BtcInterval)#",
							"dataValueType": 4
						}
					],
					"placeholder": false,
					"bulkActions": [],
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 2,
						"rowSpan": 1
					}
				},
				"parentName": "ProductInLotGridContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "DataGrid_Products_AddTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Додати тег",
					"icon": "tag-icon",
					"clicked": {
						"request": "crt.AddTagsInRecordsRequest",
						"params": {
							"dataSourceName": "DataGrid_ProductsDS",
							"filters": "$DataGrid_Products | crt.ToCollectionFilters : 'DataGrid_Products' : $DataGrid_Products_SelectionState | crt.SkipIfSelectionEmpty : $DataGrid_Products_SelectionState"
						}
					},
					"items": []
				},
				"parentName": "LotProductsList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "DataGrid_Products_RemoveTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити тег",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.RemoveTagsInRecordsRequest",
						"params": {
							"dataSourceName": "DataGrid_ProductsDS",
							"filters": "$DataGrid_Products | crt.ToCollectionFilters : 'DataGrid_Products' : $DataGrid_Products_SelectionState | crt.SkipIfSelectionEmpty : $DataGrid_Products_SelectionState"
						}
					}
				},
				"parentName": "DataGrid_Products_AddTagsBulkAction",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "DataGrid_Products_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "DataGrid_Products",
							"filters": "$DataGrid_Products | crt.ToCollectionFilters : 'DataGrid_Products' : $DataGrid_Products_SelectionState | crt.SkipIfSelectionEmpty : $DataGrid_Products_SelectionState"
						}
					}
				},
				"parentName": "LotProductsList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "DataGrid_Products_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "DataGrid_ProductsDS",
							"filters": "$DataGrid_Products | crt.ToCollectionFilters : 'DataGrid_Products' : $DataGrid_Products_SelectionState | crt.SkipIfSelectionEmpty : $DataGrid_Products_SelectionState"
						}
					}
				},
				"parentName": "LotProductsList",
				"propertyName": "bulkActions",
				"index": 2
			}
		]/**SCHEMA_VIEW_CONFIG_DIFF*/,
		viewModelConfigDiff: /**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"path": [
					"attributes"
				],
				"values": {
					"DataGrid_Lots": {
						"isCollection": true,
						"modelConfig": {
							"path": "LotsDS",
							"filterAttributes": [
								{
									"loadOnChange": true,
									"name": "DataGrid_Lots_PredefinedFilter"
								},
								{
									"name": "LotsSearchButton_DataGrid_Lots",
									"loadOnChange": true
								},
								{
									"name": "FolderTree_active_folder_filter",
									"loadOnChange": true
								}
							],
							"sortingConfig": {
								"default": [
									{
										"direction": "desc",
										"columnName": "BtcLotName"
									}
								]
							}
						},
						"viewModelConfig": {
							"attributes": {
								"LotsDS_BtcLotName": {
									"modelConfig": {
										"path": "LotsDS.BtcLotName"
									}
								},
								"LotsDS_BtcLotType": {
									"modelConfig": {
										"path": "LotsDS.BtcLotType"
									}
								},
								"LotsDS_Id": {
									"modelConfig": {
										"path": "LotsDS.Id"
									}
								}
							}
						}
					},
					"DataGrid_Lots_PredefinedFilter": {
						"value": {
							"items": {
								"7056c16a-baa9-484b-8a81-be597b3b2963": {
									"filterType": 2,
									"comparisonType": 1,
									"isEnabled": true,
									"trimDateTimeParameterToDate": false,
									"leftExpression": {
										"expressionType": 0,
										"columnPath": "Id"
									},
									"isAggregative": false,
									"dataValueType": 0,
									"isNull": true
								}
							},
							"logicalOperation": 0,
							"isEnabled": true,
							"filterType": 6,
							"rootSchemaName": "BtcLot"
						}
					},
					"DataGrid_Products": {
						"isCollection": true,
						"modelConfig": {
							"path": "DataGrid_ProductsDS",
							"filterAttributes": [
								{
									"loadOnChange": true,
									"name": "DataGrid_Products_PredefinedFilter"
								}
							],
							"sortingConfig": {
								"default": []
							}
						},
						"viewModelConfig": {
							"attributes": {
								"DataGrid_ProductsDS_BtcNomenclature": {
									"modelConfig": {
										"path": "DataGrid_ProductsDS.BtcNomenclature"
									}
								},
								"DataGrid_ProductsDS_BtcOldPrice": {
									"modelConfig": {
										"path": "DataGrid_ProductsDS.BtcOldPrice"
									}
								},
								"DataGrid_ProductsDS_BtcDiscountPercentage": {
									"modelConfig": {
										"path": "DataGrid_ProductsDS.BtcDiscountPercentage"
									}
								},
								"DataGrid_ProductsDS_BtcDiscountSum": {
									"modelConfig": {
										"path": "DataGrid_ProductsDS.BtcDiscountSum"
									}
								},
								"DataGrid_ProductsDS_BtcNacinca1": {
									"modelConfig": {
										"path": "DataGrid_ProductsDS.BtcNacinca1"
									}
								},
								"DataGrid_ProductsDS_BtcNacinca2": {
									"modelConfig": {
										"path": "DataGrid_ProductsDS.BtcNacinca2"
									}
								},
								"DataGrid_ProductsDS_BtcPDV": {
									"modelConfig": {
										"path": "DataGrid_ProductsDS.BtcPDV"
									}
								},
								"DataGrid_ProductsDS_BtcSumPDV": {
									"modelConfig": {
										"path": "DataGrid_ProductsDS.BtcSumPDV"
									}
								},
								"DataGrid_ProductsDS_BtcPriceWithPDV": {
									"modelConfig": {
										"path": "DataGrid_ProductsDS.BtcPriceWithPDV"
									}
								},
								"DataGrid_ProductsDS_BtcPeriod": {
									"modelConfig": {
										"path": "DataGrid_ProductsDS.BtcPeriod"
									}
								},
								"DataGrid_ProductsDS_BtcPeriodPlus": {
									"modelConfig": {
										"path": "DataGrid_ProductsDS.BtcPeriodPlus"
									}
								},
								"DataGrid_ProductsDS_BtcInterval": {
									"modelConfig": {
										"path": "DataGrid_ProductsDS.BtcInterval"
									}
								},
								"DataGrid_ProductsDS_Id": {
									"modelConfig": {
										"path": "DataGrid_ProductsDS.Id"
									}
								}
							}
						}
					},
					"SelectedLot": {
						"modelConfig": {
							"path": "PageParameters.SelectedLot"
						}
					},
					"Order": {
						"modelConfig": {
							"path": "PageParameters.Order"
						}
					},
					"DataGrid_Products_PredefinedFilter": {
						"value": {
							"items": {
								"30b059e5-79b0-4feb-95fa-4d7e8f366a49": {
									"filterType": 1,
									"comparisonType": 3,
									"isEnabled": true,
									"trimDateTimeParameterToDate": false,
									"leftExpression": {
										"expressionType": 0,
										"columnPath": "Id"
									},
									"isAggregative": false,
									"dataValueType": 0,
									"rightExpression": {
										"expressionType": 2,
										"parameter": {
											"dataValueType": 0,
											"value": "00000000-0000-0000-0000-000000000000"
										}
									}
								}
							},
							"logicalOperation": 0,
							"isEnabled": true,
							"filterType": 6,
							"rootSchemaName": "BtcMainDial"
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
						"LotsDS": {
							"type": "crt.EntityDataSource",
							"scope": "viewElement",
							"config": {
								"entitySchemaName": "BtcLot",
								"attributes": {
									"BtcLotName": {
										"path": "BtcLotName"
									},
									"BtcLotType": {
										"path": "BtcLotType"
									}
								}
							}
						},
						"DataGrid_ProductsDS": {
							"type": "crt.EntityDataSource",
							"scope": "viewElement",
							"config": {
								"entitySchemaName": "BtcMainDial",
								"attributes": {
									"BtcNomenclature": {
										"path": "BtcNomenclature"
									},
									"BtcOldPrice": {
										"path": "BtcOldPrice"
									},
									"BtcDiscountPercentage": {
										"path": "BtcDiscountPercentage"
									},
									"BtcDiscountSum": {
										"path": "BtcDiscountSum"
									},
									"BtcNacinca1": {
										"path": "BtcNacinca1"
									},
									"BtcNacinca2": {
										"path": "BtcNacinca2"
									},
									"BtcPDV": {
										"path": "BtcPDV"
									},
									"BtcSumPDV": {
										"path": "BtcSumPDV"
									},
									"BtcPriceWithPDV": {
										"path": "BtcPriceWithPDV"
									},
									"BtcPeriod": {
										"path": "BtcPeriod"
									},
									"BtcPeriodPlus": {
										"path": "BtcPeriodPlus"
									},
									"BtcInterval": {
										"path": "BtcInterval"
									}
								}
							}
						}
					}
				}
			}
		]/**SCHEMA_MODEL_CONFIG_DIFF*/,
		handlers: /**SCHEMA_HANDLERS*/expertus.ui.pages.EdlOrderLot_SearchPage()/**SCHEMA_HANDLERS*/,
		converters: /**SCHEMA_CONVERTERS*/{}/**SCHEMA_CONVERTERS*/,
		validators: /**SCHEMA_VALIDATORS*/{}/**SCHEMA_VALIDATORS*/
	};
});