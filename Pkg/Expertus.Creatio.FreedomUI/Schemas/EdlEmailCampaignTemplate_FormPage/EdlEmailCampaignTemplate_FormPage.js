define("EdlEmailCampaignTemplate_FormPage", /**SCHEMA_DEPS*/["@expertus"]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/(expertus)/**SCHEMA_ARGS*/ {
	return {
		viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
			{
				"operation": "remove",
				"name": "CardButtonToggleGroup"
			},
			{
				"operation": "merge",
				"name": "CardContentWrapper",
				"values": {
					"padding": {
						"left": "small",
						"right": "small",
						"top": "none",
						"bottom": "none"
					},
					"visible": true,
					"color": "transparent",
					"borderRadius": "none"
				}
			},
			{
				"operation": "remove",
				"name": "SideContainer"
			},
			{
				"operation": "remove",
				"name": "SideAreaProfileContainer"
			},
			{
				"operation": "merge",
				"name": "CenterContainer",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 2,
						"rowSpan": 1
					}
				}
			},
			{
				"operation": "remove",
				"name": "Tabs"
			},
			{
				"operation": "remove",
				"name": "GeneralInfoTab"
			},
			{
				"operation": "remove",
				"name": "GeneralInfoTabContainer"
			},
			{
				"operation": "remove",
				"name": "CardToggleTabPanel"
			},
			{
				"operation": "remove",
				"name": "FeedTabContainer"
			},
			{
				"operation": "remove",
				"name": "Feed"
			},
			{
				"operation": "remove",
				"name": "FeedTabContainerHeaderContainer"
			},
			{
				"operation": "remove",
				"name": "FeedTabContainerHeaderLabel"
			},
			{
				"operation": "remove",
				"name": "AttachmentsTabContainer"
			},
			{
				"operation": "remove",
				"name": "AttachmentList"
			},
			{
				"operation": "remove",
				"name": "AttachmentsTabContainerHeaderContainer"
			},
			{
				"operation": "remove",
				"name": "AttachmentsTabContainerHeaderLabel"
			},
			{
				"operation": "remove",
				"name": "AttachmentAddButton"
			},
			{
				"operation": "remove",
				"name": "AttachmentRefreshButton"
			},
			{
				"operation": "insert",
				"name": "SideAreaProfileContainer",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 32px)",
					"columns": [
						"minmax(64px, 1fr)",
						"minmax(64px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"padding": {
						"top": "medium",
						"right": "large",
						"bottom": "medium",
						"left": "large"
					},
					"layoutConfig": {},
					"color": "primary",
					"borderRadius": "medium",
					"items": [],
					"visible": true
				},
				"parentName": "CardContentContainer",
				"propertyName": "items",
				"index": 0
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
					"label": "$Resources.Strings.Name",
					"control": "$Name",
					"labelPosition": "above",
					"visible": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "SideAreaProfileContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "SendChannel",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.Channel",
					"labelPosition": "above",
					"control": "$Channel",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "SideAreaProfileContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "FiltersExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(FiltersExpansionPanel_title)#",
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
					"visible": true
				},
				"parentName": "SideAreaProfileContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridContainer_jbbwa2x",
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
				"parentName": "FiltersExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_5dd1677",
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
				"parentName": "GridContainer_jbbwa2x",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FiltersGridContainer",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 32px)",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": [],
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					}
				},
				"parentName": "FiltersExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "AdvancedFilterContainer",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.GridContainer",
					"columns": [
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
					}
				},
				"parentName": "FiltersGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "AudienceAdvancedFilters",
				"values": {
					"type": "edl.AdvancedFilters",
					"rootSchemaName": "Contact",
					"value": "$Filter"
				},
				"parentName": "AdvancedFilterContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ContactsFolderTree",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.FolderTree",
					"caption": "#ResourceString(FolderTree_577k9sm_caption)#",
					"sourceSchemaName": "ContactFolder",
					"rootSchemaName": "Contact"
				},
				"parentName": "FiltersGridContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "CampaignsExpansionPanel",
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
					"title": "#ResourceString(ExpansionPanel_vfor5h3_title)#",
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
					"visible": true
				},
				"parentName": "SideAreaProfileContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "GridContainer_wehhvh0",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 24px)",
					"columns": [
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": [],
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					}
				},
				"parentName": "CampaignsExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CampaignsFlexContainer",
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
				"parentName": "GridContainer_wehhvh0",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "AddCampaignButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(AddCampaingButton_caption)#",
					"icon": "add-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.CreateRecordRequest",
						"params": {
							"entityName": "EdlEmailCampaign",
							"defaultValues": [
								{
									"attributeName": "Filter",
									"value": "$Filter"
								},
								{
									"attributeName": "Template",
									"value": "$Id"
								},
								{
									"attributeName": "Channel",
									"value": "$Channel"
								}
							]
						}
					},
					"visible": true,
					"clickMode": "default"
				},
				"parentName": "CampaignsFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CampaignsRefreshBtn",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(CampaignsRefreshBtn_caption)#",
					"icon": "reload-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.LoadDataRequest",
						"params": {
							"config": {
								"loadType": "reload",
								"useLastLoadParameters": true
							},
							"dataSourceName": "GridDetail_5g3z748DS"
						}
					},
					"visible": true,
					"clickMode": "default"
				},
				"parentName": "CampaignsFlexContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "CampaignsSearchFilte",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_cdmdqc7_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"GridDetail_5g3z748"
					]
				},
				"parentName": "CampaignsFlexContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "EmailCampaignsGrid",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 32px)",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": [],
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					}
				},
				"parentName": "CampaignsExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "EmailCampaignsList",
				"values": {
					"type": "crt.DataGrid",
					"layoutConfig": {
						"colSpan": 2,
						"column": 1,
						"row": 1,
						"rowSpan": 24
					},
					"selectedRows": "$GridDetail_5g3z748_SelectedRows",
					"_filterOptions": {
						"expose": [],
						"from": "GridDetail_5g3z748_SelectedRows"
					},
					"visible": true,
					"fitContent": true,
					"items": "$GridDetail_5g3z748",
					"primaryColumnName": "GridDetail_5g3z748DS_Id",
					"columns": [
						{
							"id": "5263e2cb-d28d-26a4-44fb-a90d93f64f3c",
							"code": "GridDetail_5g3z748DS_Name",
							"path": "Name",
							"caption": "#ResourceString(GridDetail_5g3z748DS_Name)#",
							"dataValueType": 28,
							"width": 300
						},
						{
							"id": "3a9a6678-4f3a-bc04-eda9-9715a03a30bf",
							"code": "GridDetail_5g3z748DS_StartDate",
							"path": "StartDate",
							"caption": "#ResourceString(GridDetail_5g3z748DS_StartDate)#",
							"dataValueType": 7,
							"width": 150
						},
						{
							"id": "4e84b0d6-5a49-02ec-265b-03c0de9843d1",
							"code": "GridDetail_5g3z748DS_EndDate",
							"path": "EndDate",
							"caption": "#ResourceString(GridDetail_5g3z748DS_EndDate)#",
							"dataValueType": 7,
							"width": 150
						},
						{
							"id": "106d6cf9-cfa1-f867-4fac-df5bfe06508c",
							"code": "GridDetail_5g3z748DS_EsputnikTemplate",
							"path": "EsputnikTemplate",
							"caption": "#ResourceString(GridDetail_5g3z748DS_EsputnikTemplate)#",
							"dataValueType": 27,
							"width": 180
						},
						{
							"id": "f314ee55-422b-6048-4934-d02c078d8a17",
							"code": "GridDetail_5g3z748DS_EsputnikAccount",
							"path": "EsputnikAccount",
							"caption": "#ResourceString(GridDetail_5g3z748DS_EsputnikAccount)#",
							"dataValueType": 10,
							"referenceSchemaName": "EdlEsputnikAccount",
							"width": 200
						},
						{
							"id": "412ea5e5-208f-1a51-295f-479af2a02951",
							"code": "GridDetail_5g3z748DS_Author",
							"path": "Author",
							"caption": "#ResourceString(GridDetail_5g3z748DS_Author)#",
							"dataValueType": 10,
							"referenceSchemaName": "Contact",
							"width": 200
						},
						{
							"id": "c7db9410-2d7f-c85f-63d4-c5b5c1d1f3c1",
							"code": "GridDetail_5g3z748DS_Status",
							"path": "Status",
							"caption": "#ResourceString(GridDetail_5g3z748DS_Status)#",
							"dataValueType": 10,
							"referenceSchemaName": "EdlEmailCampaignStatus"
						}
					],
					"features": {
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					}
				},
				"parentName": "EmailCampaignsGrid",
				"propertyName": "items",
				"index": 0
			}
		]/**SCHEMA_VIEW_CONFIG_DIFF*/,
		viewModelConfig: /**SCHEMA_VIEW_MODEL_CONFIG*/{
			"attributes": {
				"Id": {
					"modelConfig": {
						"path": "PDS.Id"
					}
				},
				"Name": {
					"modelConfig": {
						"path": "PDS.Name"
					}
				},
				"Channel": {
					"modelConfig": {
						"path": "PDS.Channel"
					}
				},
				"Filter": {
					"modelConfig": {
						"path": "PDS.Filter"
					}
				},
				"ContactsFolderTree_visible": {
					"value": true
				},
				"ContactsFolderTree_items": {
					"isCollection": true,
					"viewModelConfig": {
						"attributes": {
							"Id": {
								"modelConfig": {
									"path": "ContactsFolderTree_items_DS.Id"
								}
							},
							"Name": {
								"modelConfig": {
									"path": "ContactsFolderTree_items_DS.Name"
								}
							},
							"ParentId": {
								"modelConfig": {
									"path": "ContactsFolderTree_items_DS.Parent.Id"
								}
							},
							"FilterData": {
								"modelConfig": {
									"path": "ContactsFolderTree_items_DS.SearchData"
								}
							}
						}
					},
					"modelConfig": {
						"path": "ContactsFolderTree_items_DS",
						"filterAttributes": [
							{
								"name": "ContactsFolderTree_items_DS_filter",
								"loadOnChange": true
							}
						]
					},
					"embeddedModel": {
						"name": "ContactsFolderTree_items_DS",
						"config": {
							"type": "crt.EntityDataSource",
							"config": {
								"entitySchemaName": "ContactFolder"
							}
						}
					}
				},
				"ContactsFolderTree_active_folder_id": {},
				"ContactsFolderTree_active_folder_name": {},
				"ContactsFolderTree_active_folder_filter": {
					"value": {}
				},
				"ContactsFolderTree_items_DS_filter": {
					"value": {
						"isEnabled": true,
						"trimDateTimeParameterToDate": false,
						"filterType": 6,
						"logicalOperation": 0,
						"items": {
							"fc2e495a-7449-759a-09a1-6dd3c9ee4108": {
								"isEnabled": true,
								"trimDateTimeParameterToDate": false,
								"filterType": 1,
								"comparisonType": 3,
								"leftExpression": {
									"expressionType": 0,
									"columnPath": "FolderType"
								},
								"rightExpression": {
									"expressionType": 2,
									"parameter": {
										"dataValueType": 1,
										"value": "65ca0946-0084-4874-b117-c13199af3b95"
									}
								}
							}
						}
					}
				},
				"GridDetail_5g3z748": {
					"isCollection": true,
					"modelConfig": {
						"path": "GridDetail_5g3z748DS",
						"sortingConfig": {
							"default": [
								{
									"direction": "desc",
									"columnName": "StartDate"
								}
							]
						}
					},
					"viewModelConfig": {
						"attributes": {
							"GridDetail_5g3z748DS_Name": {
								"modelConfig": {
									"path": "GridDetail_5g3z748DS.Name"
								}
							},
							"GridDetail_5g3z748DS_StartDate": {
								"modelConfig": {
									"path": "GridDetail_5g3z748DS.StartDate"
								}
							},
							"GridDetail_5g3z748DS_EndDate": {
								"modelConfig": {
									"path": "GridDetail_5g3z748DS.EndDate"
								}
							},
							"GridDetail_5g3z748DS_EsputnikTemplate": {
								"modelConfig": {
									"path": "GridDetail_5g3z748DS.EsputnikTemplate"
								}
							},
							"GridDetail_5g3z748DS_EsputnikAccount": {
								"modelConfig": {
									"path": "GridDetail_5g3z748DS.EsputnikAccount"
								}
							},
							"GridDetail_5g3z748DS_Author": {
								"modelConfig": {
									"path": "GridDetail_5g3z748DS.Author"
								}
							},
							"GridDetail_5g3z748DS_Status": {
								"modelConfig": {
									"path": "GridDetail_5g3z748DS.Status"
								}
							},
							"GridDetail_5g3z748DS_Id": {
								"modelConfig": {
									"path": "GridDetail_5g3z748DS.Id"
								}
							}
						}
					}
				},
				"SendingChannel": {
					"modelConfig": {
						"path": "PageParameters.SendingChannel"
					}
				}
			}
		}/**SCHEMA_VIEW_MODEL_CONFIG*/,
		modelConfig: /**SCHEMA_MODEL_CONFIG*/{
			"dataSources": {
				"PDS": {
					"type": "crt.EntityDataSource",
					"config": {
						"entitySchemaName": "EdlEmailCampaignTemplate"
					},
					"scope": "page"
				},
				"GridDetail_5g3z748DS": {
					"type": "crt.EntityDataSource",
					"scope": "viewElement",
					"config": {
						"entitySchemaName": "EdlEmailCampaign",
						"attributes": {
							"Name": {
								"path": "Name"
							},
							"StartDate": {
								"path": "StartDate"
							},
							"EndDate": {
								"path": "EndDate"
							},
							"EsputnikTemplate": {
								"path": "EsputnikTemplate"
							},
							"EsputnikAccount": {
								"path": "EsputnikAccount"
							},
							"Author": {
								"path": "Author"
							},
							"Status": {
								"path": "Status"
							}
						}
					}
				}
			},
			"primaryDataSourceName": "PDS",
			"dependencies": {
				"GridDetail_5g3z748DS": [
					{
						"attributePath": "Template",
						"relationPath": "PDS.Id"
					}
				]
			}
		}/**SCHEMA_MODEL_CONFIG*/,
		handlers: /**SCHEMA_HANDLERS*/expertus.ui.pages.EdlEmailCampaignTemplate_FormPage()/**SCHEMA_HANDLERS*/,
		converters: /**SCHEMA_CONVERTERS*/{}/**SCHEMA_CONVERTERS*/,
		validators: /**SCHEMA_VALIDATORS*/{}/**SCHEMA_VALIDATORS*/
	};
});