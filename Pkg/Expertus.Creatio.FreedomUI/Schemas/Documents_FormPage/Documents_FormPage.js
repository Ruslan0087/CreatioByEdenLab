define("Documents_FormPage", /**SCHEMA_DEPS*/["@expertus"]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/(expertus)/**SCHEMA_ARGS*/ {
	return {
		viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"name": "Number",
				"values": {
					"readonly": true
				}
			},
			{
				"operation": "merge",
				"name": "Type",
				"values": {
					"readonly": true
				}
			},
			{
				"operation": "merge",
				"name": "Status",
				"values": {
					"readonly": true
				}
			},
			{
				"operation": "merge",
				"name": "Date",
				"values": {
					"readonly": true
				}
			},
			{
				"operation": "merge",
				"name": "Owner",
				"values": {
					"readonly": true
				}
			},
			{
				"operation": "merge",
				"name": "Contract",
				"values": {
					"readonly": true
				}
			},
			{
				"operation": "merge",
				"name": "Order",
				"values": {
					"readonly": true
				}
			},
			{
				"operation": "merge",
				"name": "Account",
				"values": {
					"readonly": true
				}
			},
			{
				"operation": "merge",
				"name": "Contact",
				"values": {
					"readonly": true
				}
			},
			{
				"operation": "remove",
				"name": "RelatedDocumentsList",
				"properties": [
					"activeRow",
					"_filterOptions",
					"selectionState",
					"_selectionOptions"
				]
			},
			{
				"operation": "insert",
				"name": "DocumentLinkExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(DocumentLinkExpansionPanel_title)#",
					"toggleType": "material",
					"togglePosition": "before",
					"expanded": true,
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
				"parentName": "GeneralInfoTabContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "DocumentLinkToolsGridContainer",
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
				"parentName": "DocumentLinkExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "DocumentLinkToolsFlexContainer",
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
				"parentName": "DocumentLinkToolsGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "DocumentLinkRefreshButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(DocumentLinkRefreshButton_caption)#",
					"icon": "reload-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.LoadDataRequest",
						"params": {
							"config": {
								"loadType": "reload"
							},
							"dataSourceName": "DocumentLinkListDS"
						}
					}
				},
				"parentName": "DocumentLinkToolsFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "DocumentLinkGridContainer",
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
				"parentName": "DocumentLinkExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "DocumentLinkGridDetail",
				"values": {
					"type": "crt.DataGrid",
					"layoutConfig": {
						"colSpan": 2,
						"column": 1,
						"row": 1,
						"rowSpan": 8
					},
					"features": {
						"rows": {
							"selection": false
						},
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					},
					"items": "$DocumentLinkList",
					"selectionState": "$DocumentLinkList_SelectionState",
					"_selectionOptions": {
						"attribute": "DocumentLinkList_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "DocumentLinkListDS_Id",
					"columns": [
						{
							"id": "98c3e174-618c-4b62-6516-b96e448b1e8a",
							"code": "DocumentLinkListDS_Name",
							"caption": "#ResourceString(DocumentLinkListDS_Name)#",
							"dataValueType": 28,
							"width": 900
						},
						{
							"id": "04762110-28c1-4ef3-870d-1f22573aede1",
							"code": "DocumentLinkListDS_EdlFileExtension",
							"caption": "#ResourceString(DocumentLinkListDS_EdlFileExtension)#",
							"dataValueType": 10,
							"width": 180
						}
					],
					"rowToolbarItems": [{
						"type": "crt.MenuItem",
						"caption": "$DocumentLinkList.DocumentLinkListDS_EdlFileExtension | edl.GetFileMenuItemCaptionConverter",
						"icon": "document-button-icon",
						"clicked": {
							"request": "edl.GetFileClickRequest",
							"params": {
								"recordId": "$DocumentLinkList.DocumentLinkListDS_Id",
								"link": "$DocumentLinkList.DocumentLinkListDS_Name"
							}
						}
					}],
					"bulkActions": []
				},
				"parentName": "DocumentLinkGridContainer",
				"propertyName": "items",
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
					"DocumentLinkList": {
						"isCollection": true,
						"modelConfig": {
							"path": "DocumentLinkListDS",
							"filterAttributes": [
								{
									"loadOnChange": true,
									"name": "DocumentLinkList_TypeFilter"
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"DocumentLinkListDS_Name": {
									"modelConfig": {
										"path": "DocumentLinkListDS.Name"
									}
								},
								"DocumentLinkListDS_EdlFileExtension": {
									"modelConfig": {
										"path": "DocumentLinkListDS.EdlFileExtension"
									}
								},
								"DocumentLinkListDS_Id": {
									"modelConfig": {
										"path": "DocumentLinkListDS.Id"
									}
								}
							}
						}
					},
					"DocumentLinkList_TypeFilter": {
						"value": null
					},
					"AttachmentList_TypeFilter": {
						"value": null
					},
					"DocumentLinkDeleteBulkActionDisabled": {
						"value": true
					},
					"OrderStage": {
						"modelConfig": {
							"path": "PDS.Order.BtcOrderStage"
						}
					}
				}
			},
			{
				"operation": "merge",
				"path": [
					"attributes",
					"AttachmentList",
					"modelConfig"
				],
				"values": {
					"filterAttributes": [
						{
							"loadOnChange": true,
							"name": "AttachmentList_TypeFilter"
						}
					]
				}
			}
		]/**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/,
		modelConfigDiff: /**SCHEMA_MODEL_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"path": [
					"dataSources"
				],
				"values": {
					"DocumentLinkListDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "DocumentFile",
							"attributes": {
								"Name": {
									"path": "Name"
								}
							}
						}
					}
				}
			},
			{
				"operation": "merge",
				"path": [
					"dependencies"
				],
				"values": {
					"DocumentLinkListDS": [
						{
							"attributePath": "Document",
							"relationPath": "PDS.Id"
						}
					]
				}
			}
		]/**SCHEMA_MODEL_CONFIG_DIFF*/,
		handlers: /**SCHEMA_HANDLERS*/expertus.ui.pages.Documents_FormPage()/**SCHEMA_HANDLERS*/,
		converters: /**SCHEMA_CONVERTERS*/expertus.ui.converters.Documents_FormPage_Converters()/**SCHEMA_CONVERTERS*/,
		validators: /**SCHEMA_VALIDATORS*/{}/**SCHEMA_VALIDATORS*/
	};
});