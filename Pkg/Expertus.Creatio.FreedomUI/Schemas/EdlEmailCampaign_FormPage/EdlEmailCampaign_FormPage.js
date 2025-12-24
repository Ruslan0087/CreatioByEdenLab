define("EdlEmailCampaign_FormPage", /**SCHEMA_DEPS*/["@expertus"]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/(expertus)/**SCHEMA_ARGS*/ {
	return {
		viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"name": "SaveButton",
				"values": {
					"size": "large",
					"iconPosition": "only-text"
				}
			},
			{
				"operation": "remove",
				"name": "CardButtonToggleGroup"
			},
			{
				"operation": "merge",
				"name": "SideContainer",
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
				"operation": "merge",
				"name": "SideAreaProfileContainer",
				"values": {
					"columns": [
						"minmax(64px, 1fr)",
						"minmax(64px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"visible": true
				}
			},
			{
				"operation": "remove",
				"name": "CenterContainer"
			},
			{
				"operation": "remove",
				"name": "CardContentContainer"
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
				"name": "TemplateNotExistInEsputnikLabel",
				"values": {
					"type": "crt.Label",
					"caption": "#MacrosTemplateString(#ResourceString(TemplateNotExistInEsputnikLabel_caption)#)#",
					"labelType": "headline-3",
					"labelThickness": "normal",
					"labelEllipsis": false,
					"labelColor": "#DB0A0AF7",
					"labelBackgroundColor": "transparent",
					"labelTextAlign": "start",
					"layoutConfig": {},
					"visible": "$IsTemplateNotExistInEsputnikLabelVisible"
				},
				"parentName": "TitleContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "StageProgressBar",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.EntityStageProgressBar",
					"saveOnChange": false,
					"askUserToChangeSchema": true,
					"entityName": "EdlEmailCampaign",
					"visible": true
				},
				"parentName": "SideAreaProfileContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "HeaderFlexContainer",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.FlexContainer",
					"direction": "column",
					"items": [],
					"fitContent": true
				},
				"parentName": "SideAreaProfileContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "HeaderGrid",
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
					}
				},
				"parentName": "HeaderFlexContainer",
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
					"multiline": false,
					"label": "$Resources.Strings.Name",
					"labelPosition": "above",
					"control": "$Name",
					"visible": true,
					"placeholder": "",
					"tooltip": "",
					"readonly": true
				},
				"parentName": "HeaderGrid",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "Author",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.Author",
					"labelPosition": "above",
					"control": "$Author",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"placeholder": "",
					"tooltip": "",
					"readonly": true
				},
				"parentName": "HeaderGrid",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "addRecord_jxp27i4",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_jxp27i4_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "Author",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "StartDate",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.DateTimePicker",
					"pickerType": "datetime",
					"label": "$Resources.Strings.StartDate",
					"labelPosition": "above",
					"control": "$StartDate",
					"visible": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "HeaderGrid",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "EndDate",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.DateTimePicker",
					"pickerType": "datetime",
					"label": "$Resources.Strings.EndDate",
					"labelPosition": "above",
					"control": "$EndDate",
					"visible": true,
					"placeholder": "",
					"tooltip": "",
					"readonly": true
				},
				"parentName": "HeaderGrid",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "EsputnikAccount",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.EsputnikAccount",
					"labelPosition": "above",
					"control": "$EsputnikAccount",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": "$IsEsputnikChannel",
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "HeaderGrid",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "EsputnikTemplate",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.EsputnikTemplate",
					"labelPosition": "above",
					"control": "$EsputnikTemplate",
					"visible": "$IsEsputnikChannel",
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "HeaderGrid",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "IsForSubscribersOnly",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 4,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.IsForSubscribersOnly",
					"labelPosition": "above",
					"control": "$IsForSubscribersOnly",
					"visible": "$IsEsputnikChannel",
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "HeaderGrid",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "WithCampaignParameter",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 4,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.WithCampaignParameter",
					"labelPosition": "above",
					"control": "$WithCampaignParameter",
					"visible": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "HeaderGrid",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "CampaignParametersGridContainer",
				"values": {
					"type": "crt.GridContainer",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"rows": "minmax(max-content, 32px)",
					"gap": {
						"columnGap": "none",
						"rowGap": "none"
					},
					"items": [],
					"fitContent": true,
					"visible": false,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"layoutConfig": {
						"column": 1,
						"row": 5,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "HeaderGrid",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "insert",
				"name": "CampaignParameter",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 7,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "#ResourceString(CampaignParameter_label)#",
					"labelPosition": "above",
					"control": "$CampaignParameter",
					"readonly": true,
					"visible": true,
					"placeholder": "",
					"tooltip": "",
					"listActions": [],
					"controlActions": []
				},
				"parentName": "CampaignParametersGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ListAction_te9cnsq",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "ComboBox.AddNewRecord",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "CampaignParameter",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "AddCampaignParametersButton",
				"values": {
					"layoutConfig": {
						"column": 8,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Button",
					"caption": "#ResourceString(AddCampaignParametersButton_caption)#",
					"color": "default",
					"disabled": false,
					"size": "extra-large",
					"iconPosition": "only-icon",
					"visible": "$CampaignParameter | crt.InvertBooleanValue",
					"icon": "add-button-icon",
					"clicked": {
						"request": "crt.CreateRecordRequest",
						"params": {
							"entityName": "EdlCampaignParameterInMailing",
							"defaultValues": [
								{
									"attributeName": "EmailCampaign",
									"value": "$Id"
								}
							]
						}
					},
					"clickMode": "default"
				},
				"parentName": "CampaignParametersGridContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "OpenCampaignParameterButton",
				"values": {
					"layoutConfig": {
						"column": 8,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Button",
					"caption": "#ResourceString(OpenCampaignParameterButton_caption)#",
					"color": "default",
					"disabled": false,
					"size": "extra-large",
					"iconPosition": "only-icon",
					"visible": "$CampaignParameter | crt.ToBoolean",
					"clicked": {
						"request": "crt.UpdateRecordRequest",
						"params": {
							"entityName": "EdlCampaignParameterInMailing",
							"recordId": "$CampaignParameter"
						}
					},
					"clickMode": "default",
					"icon": "edit-button-icon"
				},
				"parentName": "CampaignParametersGridContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "FiltersExpansionPanel",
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
				"name": "AudienceContactsFolderTree",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.FolderTree",
					"caption": "#ResourceString(FolderTree_dsipw0m_caption)#",
					"sourceSchemaName": "ContactFolder",
					"rootSchemaName": "Contact",
					"_filterOptions": {
						"expose": [],
						"from": [
							"AudienceContactsFolderTree_items",
							"AudienceContactsFolderTree_favoriteItems",
							"AudienceContactsFolderTree_active_folder_id"
						]
					}
				},
				"parentName": "FiltersGridContainer",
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
				"index": 1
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
				"name": "AudienceExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 4,
						"colSpan": 2,
						"rowSpan": 14
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(AudienceExpansionPanel_title)#",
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
				"name": "CampaignAudienceList",
				"values": {
					"type": "crt.DataGrid",
					"selectedRows": "$DataGrid_l4tem6o_SelectedRows",
					"visible": true,
					"fitContent": true,
					"items": "$DataGrid_l4tem6o",
					"primaryColumnName": "DataGrid_l4tem6oDS_Id",
					"columns": [
						{
							"id": "de38f911-abd7-1836-e0b9-d180797eef29",
							"code": "DataGrid_l4tem6oDS_Contact",
							"path": "Contact",
							"caption": "#ResourceString(DataGrid_l4tem6oDS_Contact)#",
							"dataValueType": 10,
							"referenceSchemaName": "Contact",
							"width": 226
						},
						{
							"id": "68eeb33e-db1e-91f1-2272-c8957710f3d2",
							"code": "DataGrid_l4tem6oDS_ContactEmail",
							"path": "Contact.Email",
							"caption": "#ResourceString(DataGrid_l4tem6oDS_ContactEmail)#",
							"dataValueType": 45,
							"width": 250
						},
						{
							"id": "2b292f4e-0bf6-22f2-1d60-09ce270e6536",
							"code": "DataGrid_l4tem6oDS_Status",
							"caption": "#ResourceString(DataGrid_l4tem6oDS_Status)#",
							"dataValueType": 27,
							"width": 206
						},
						{
							"id": "8ed90e9e-9c2f-ce2e-1db6-3ed7d728137a",
							"code": "DataGrid_l4tem6oDS_EmailCampaignStartDate",
							"path": "EmailCampaign.StartDate",
							"caption": "#ResourceString(DataGrid_l4tem6oDS_EmailCampaignStartDate)#",
							"dataValueType": 7,
							"width": 204
						},
						{
							"id": "63e0d976-673a-7a5c-5c95-303ea704768a",
							"code": "DataGrid_l4tem6oDS_EmailCampaignEndDate",
							"path": "EmailCampaign.EndDate",
							"caption": "#ResourceString(DataGrid_l4tem6oDS_EmailCampaignEndDate)#",
							"dataValueType": 7
						}
					],
					"features": {
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					}
				},
				"parentName": "AudienceExpansionPanel",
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
					"Filter": {
						"modelConfig": {
							"path": "EdlEmailCampaignDS.Filter"
						}
					},
					"Name": {
						"modelConfig": {
							"path": "EdlEmailCampaignDS.Name"
						}
					},
					"Author": {
						"modelConfig": {
							"path": "EdlEmailCampaignDS.Author"
						}
					},
					"EsputnikAccount": {
						"modelConfig": {
							"path": "EdlEmailCampaignDS.EsputnikAccount"
						},
						"validators": {
							"required": {
								"type": "crt.Required"
							}
						}
					},
					"EsputnikTemplate": {
						"modelConfig": {
							"path": "EdlEmailCampaignDS.EsputnikTemplate"
						}
					},
					"StartDate": {
						"modelConfig": {
							"path": "EdlEmailCampaignDS.StartDate"
						},
						"validators": {
							"StartDateValidator": {
								"type": "edl.StartDateValidator"
							}
						}
					},
					"EndDate": {
						"modelConfig": {
							"path": "EdlEmailCampaignDS.EndDate"
						}
					},
					"Template": {
						"modelConfig": {
							"path": "EdlEmailCampaignDS.Template"
						}
					},
					"Status": {
						"modelConfig": {
							"path": "EdlEmailCampaignDS.Status"
						}
					},
					"DataGrid_l4tem6o": {
						"isCollection": true,
						"modelConfig": {
							"path": "DataGrid_l4tem6oDS",
							"sortingConfig": {
								"default": [
									{
										"direction": "asc",
										"columnName": "ContactEmail"
									}
								]
							}
						},
						"viewModelConfig": {
							"attributes": {
								"DataGrid_l4tem6oDS_Contact": {
									"modelConfig": {
										"path": "DataGrid_l4tem6oDS.Contact"
									}
								},
								"DataGrid_l4tem6oDS_ContactEmail": {
									"modelConfig": {
										"path": "DataGrid_l4tem6oDS.ContactEmail"
									}
								},
								"DataGrid_l4tem6oDS_Status": {
									"modelConfig": {
										"path": "DataGrid_l4tem6oDS.Status"
									}
								},
								"DataGrid_l4tem6oDS_EmailCampaignStartDate": {
									"modelConfig": {
										"path": "DataGrid_l4tem6oDS.EmailCampaignStartDate"
									}
								},
								"DataGrid_l4tem6oDS_EmailCampaignEndDate": {
									"modelConfig": {
										"path": "DataGrid_l4tem6oDS.EmailCampaignEndDate"
									}
								},
								"DataGrid_l4tem6oDS_Id": {
									"modelConfig": {
										"path": "DataGrid_l4tem6oDS.Id"
									}
								}
							}
						}
					},
					"IsEsputnikChannel": {},
					"IsTemplateNotExistInEsputnikLabelVisible": {},
					"Channel": {
						"modelConfig": {
							"path": "EdlEmailCampaignDS.Template_Channel"
						}
					},
					"AudienceContactsFolderTree_visible": {
						"value": true
					},
					"AudienceContactsFolderTree_items": {
						"isCollection": true,
						"viewModelConfig": {
							"attributes": {
								"Id": {
									"modelConfig": {
										"path": "AudienceContactsFolderTree_items_DS.Id"
									}
								},
								"Name": {
									"modelConfig": {
										"path": "AudienceContactsFolderTree_items_DS.Name"
									}
								},
								"ParentId": {
									"modelConfig": {
										"path": "AudienceContactsFolderTree_items_DS.Parent.Id"
									}
								},
								"FilterData": {
									"modelConfig": {
										"path": "AudienceContactsFolderTree_items_DS.SearchData"
									}
								}
							}
						},
						"modelConfig": {
							"path": "AudienceContactsFolderTree_items_DS",
							"filterAttributes": [
								{
									"name": "AudienceContactsFolderTree_items_DS_filter",
									"loadOnChange": true
								}
							]
						},
						"embeddedModel": {
							"config": {
								"type": "crt.EntityDataSource",
								"config": {
									"entitySchemaName": "ContactFolder"
								}
							},
							"name": "AudienceContactsFolderTree_items_DS"
						}
					},
					"AudienceContactsFolderTree_active_folder_id": {},
					"AudienceContactsFolderTree_active_folder_name": {},
					"AudienceContactsFolderTree_active_folder_filter": {
						"value": {}
					},
					"AudienceContactsFolderTree_items_DS_filter": {
						"value": {
							"isEnabled": true,
							"trimDateTimeParameterToDate": false,
							"filterType": 6,
							"logicalOperation": 0,
							"items": {
								"238f2ff7-d159-9392-979c-f6def941a40b": {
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
					"IsForSubscribersOnly": {
						"modelConfig": {
							"path": "EdlEmailCampaignDS.IsForSubscribersOnly"
						}
					},
					"WithCampaignParameter": {
						"modelConfig": {
							"path": "EdlEmailCampaignDS.WithCampaignParameter"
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
					"primaryDataSourceName": "EdlEmailCampaignDS",
					"dependencies": {
						"DataGrid_l4tem6oDS": [
							{
								"attributePath": "EmailCampaign",
								"relationPath": "EdlEmailCampaignDS.Id"
							}
						]
					}
				}
			},
			{
				"operation": "merge",
				"path": [
					"dataSources"
				],
				"values": {
					"EdlEmailCampaignDS": {
						"type": "crt.EntityDataSource",
						"scope": "page",
						"config": {
							"entitySchemaName": "EdlEmailCampaign",
							"attributes": {
								"Template_Channel": {
									"type": "ForwardReference",
									"path": "Template.Channel"
								}
							}
						}
					},
					"DataGrid_l4tem6oDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "EdlEmailCampaignAudience",
							"attributes": {
								"Contact": {
									"path": "Contact"
								},
								"ContactEmail": {
									"type": "ForwardReference",
									"path": "Contact.Email"
								},
								"Status": {
									"path": "Status"
								},
								"EmailCampaignStartDate": {
									"type": "ForwardReference",
									"path": "EmailCampaign.StartDate"
								},
								"EmailCampaignEndDate": {
									"type": "ForwardReference",
									"path": "EmailCampaign.EndDate"
								}
							}
						}
					}
				}
			}
		]/**SCHEMA_MODEL_CONFIG_DIFF*/,
		handlers: /**SCHEMA_HANDLERS*/expertus.ui.pages.EdlEmailCampaign_FormPage()/**SCHEMA_HANDLERS*/,
		converters: /**SCHEMA_CONVERTERS*/{}/**SCHEMA_CONVERTERS*/,
		validators: /**SCHEMA_VALIDATORS*/expertus.ui.validators.EdlEmailCampaign_FormPage_Validators()/**SCHEMA_VALIDATORS*/
	};
});