define("Cases_FormPage", /**SCHEMA_DEPS*/["@expertus"]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/(expertus)/**SCHEMA_ARGS*/ {
	return {
		viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
			{
				"operation": "move",
				"name": "Owner",
				"parentName": "CaseInfoFlexContainer",
				"propertyName": "items",
				"index": 10
			},
			{
				"operation": "move",
				"name": "Group",
				"parentName": "CaseInfoFlexContainer",
				"propertyName": "items",
				"index": 9
			},
			{
				"operation": "merge",
				"name": "EscalateAssignToMeButtonsContainer",
				"values": {
					"layoutConfig": {}
				}
			},
			{
				"operation": "move",
				"name": "EscalateAssignToMeButtonsContainer",
				"parentName": "CaseInfoFlexContainer",
				"propertyName": "items",
				"index": 11
			},
			{
				"operation": "merge",
				"name": "AssignToMeButton",
				"values": {
					"layoutConfig": {}
				}
			},
			{
				"operation": "merge",
				"name": "CaseInfoContainer",
				"values": {
					"alignItems": "stretch"
				}
			},
			{
				"operation": "move",
				"name": "CaseInfoContainer",
				"parentName": "SideContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "merge",
				"name": "Priority",
				"values": {
					"readonly": true
				}
			},
			{
				"operation": "remove",
				"name": "ServicePact"
			},
			{
				"operation": "move",
				"name": "CaseInfoSolutionDate",
				"parentName": "TermsFlexContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "remove",
				"name": "Subject"
			},
			{
				"operation": "move",
				"name": "Origin",
				"parentName": "CaseGeneralInfoTab",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "remove",
				"name": "SupportLevel"
			},
			{
				"operation": "merge",
				"name": "TermsExpansionPanel",
				"values": {
					"expanded": false
				}
			},
			{
				"operation": "merge",
				"name": "CaseLifecycleExpansionPanel",
				"values": {
					"expanded": false
				}
			},
			{
				"operation": "move",
				"name": "CaseLifecycleExpansionPanel",
				"parentName": "CaseGeneralInfoTab",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "remove",
				"name": "CaseLifecycleSearchFilter",
				"properties": [
					"targetAttributes"
				]
			},
			{
				"operation": "merge",
				"name": "CaseLifecycleSearchFilter",
				"values": {
					"_filterOptions": {
						"expose": [
							{
								"attribute": "CaseLifecycleSearchFilter_CaseLifecycleList",
								"converters": [
									{
										"converter": "crt.SearchFilterAttributeConverter",
										"args": [
											"CaseLifecycleList"
										]
									}
								]
							}
						],
						"from": [
							"CaseLifecycleSearchFilter_SearchValue",
							"CaseLifecycleSearchFilter_FilteredColumnsGroups"
						]
					}
				}
			},
			{
				"operation": "merge",
				"name": "SubordinateCasesExpansionPanel",
				"values": {
					"expanded": false
				}
			},
			{
				"operation": "remove",
				"name": "SubordinateCasesSearchFilter",
				"properties": [
					"targetAttributes"
				]
			},
			{
				"operation": "merge",
				"name": "SubordinateCasesSearchFilter",
				"values": {
					"_filterOptions": {
						"expose": [
							{
								"attribute": "SubordinateCasesSearchFilter_SubordinateCasesList",
								"converters": [
									{
										"converter": "crt.SearchFilterAttributeConverter",
										"args": [
											"SubordinateCasesList"
										]
									}
								]
							}
						],
						"from": [
							"SubordinateCasesSearchFilter_SearchValue",
							"SubordinateCasesSearchFilter_FilteredColumnsGroups"
						]
					}
				}
			},
			{
				"operation": "merge",
				"name": "ActivitiesAddButton",
				"values": {
					"menuItems": [],
					"layoutConfig": {}
				}
			},
			{
				"operation": "remove",
				"name": "ActivitiesSearchFilter"
			},
			{
				"operation": "merge",
				"name": "ActivitiesList",
				"values": {
					"features": {
						"editable": {
							"enable": false,
							"itemsCreation": false
						},
						"rows": {
							"numeration": false
						}
					},
					"fitContent": true
				}
			},
			{
				"operation": "merge",
				"name": "Solution",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 2
					}
				}
			},
			{
				"operation": "merge",
				"name": "ClosureCode",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				}
			},
			{
				"operation": "remove",
				"name": "ParentCase"
			},
			{
				"operation": "remove",
				"name": "SolvedOnSupportLevel"
			},
			{
				"operation": "merge",
				"name": "FeedbackExpansionPanel",
				"values": {
					"expanded": false
				}
			},
			{
				"operation": "merge",
				"name": "SatisfactionLevel",
				"values": {
					"readonly": false
				}
			},
			{
				"operation": "merge",
				"name": "SatisfactionLevelComment",
				"values": {
					"readonly": false
				}
			},
			{
				"operation": "merge",
				"name": "KnowledgeBaseArticlesExpansionPanel",
				"values": {
					"expanded": false
				}
			},
			{
				"operation": "remove",
				"name": "KnowledgeBaseArticlesSearchFilter",
				"properties": [
					"targetAttributes"
				]
			},
			{
				"operation": "merge",
				"name": "KnowledgeBaseArticlesSearchFilter",
				"values": {
					"_filterOptions": {
						"expose": [
							{
								"attribute": "KnowledgeBaseArticlesSearchFilter_KnowledgeBaseArticlesList",
								"converters": [
									{
										"converter": "crt.SearchFilterAttributeConverter",
										"args": [
											"KnowledgeBaseArticlesList"
										]
									}
								]
							}
						],
						"from": [
							"KnowledgeBaseArticlesSearchFilter_SearchValue",
							"KnowledgeBaseArticlesSearchFilter_FilteredColumnsGroups"
						]
					}
				}
			},
			{
				"operation": "insert",
				"name": "ChangeQueueItemDateButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(ChangeQueueItemDateButton_caption)#",
					"color": "default",
					"disabled": false,
					"size": "large",
					"iconPosition": "only-text",
					"visible": false,
					"clicked": {
						"request": "edl.ChangeQueueItemDateRequest",
						"params": {}
					}
				},
				"parentName": "ActionButtonsContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "PostponeQueueItemButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(PostponeQueueItemButton_caption)#",
					"color": "default",
					"disabled": false,
					"size": "large",
					"iconPosition": "only-text",
					"visible": false,
					"clicked": {
						"request": "edl.PostponeQueueItemRequest",
						"params": {}
					}
				},
				"parentName": "ActionButtonsContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "MessageComposerContainer",
				"values": {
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
					"padding": {
						"top": "medium",
						"right": "large",
						"bottom": "medium",
						"left": "large"
					},
					"color": "primary",
					"borderRadius": "medium",
					"visible": true
				},
				"parentName": "ProgressBarContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "MessageComposerForEmails",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.MessageComposerSelector",
					"items": [],
					"visible": true,
					"defaultChannel": "crt.EmailComposer"
				},
				"parentName": "MessageComposerContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "EmailComposer_8rr43hs",
				"values": {
					"type": "crt.EmailComposer",
					"classes": [
						"view-element"
					],
					"sortedByColumn": "CreatedOn",
					"data": {
						"uId": "32ccaac8-08ab-c696-ce55-f1b03b63f61e",
						"schemaType": "Email",
						"sortedByColumn": "CreatedOn",
						"typeName": "crt.EmailComposer",
						"caption": "Email"
					},
					"recordId": "$Id",
					"defaultSenderRequest": "crt.DefaultSenderComposerRequest",
					"entitySchemaName": "Case",
					"bindingColumns": [
						{
							"activityColumnName": "Owner",
							"formAttributeName": "CreatedBy"
						}
					]
				},
				"parentName": "MessageComposerForEmails",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CreatedBy",
				"values": {
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.CreatedBy",
					"labelPosition": "auto",
					"control": "$CreatedBy",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": "",
					"layoutConfig": {}
				},
				"parentName": "CaseInfoFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "SearchContactFlexContainer",
				"values": {
					"type": "crt.FlexContainer",
					"direction": "row",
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
					"alignItems": "flex-end",
					"justifyContent": "end",
					"gap": "none",
					"wrap": "wrap"
				},
				"parentName": "CaseInfoFlexContainer",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "SearchContactButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(SearchContactButton_caption)#",
					"color": "default",
					"disabled": false,
					"size": "medium",
					"iconPosition": "right-icon",
					"icon": "person-button-icon",
					"menuItems": [],
					"clickMode": "default",
					"visible": true,
					"clicked": {
						"request": "edl.SearchContactClickRequest"
					},
					"layoutConfig": {}
				},
				"parentName": "SearchContactFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcOrder",
				"values": {
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.BtcOrder",
					"labelPosition": "auto",
					"control": "$BtcOrder",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"readonly": false
				},
				"parentName": "CaseInfoFlexContainer",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "CreatePaidDocumentsFlexContainer",
				"values": {
					"type": "crt.FlexContainer",
					"direction": "row",
					"items": [],
					"fitContent": true,
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "medium",
						"right": "none",
						"bottom": "large",
						"left": "none"
					},
					"alignItems": "flex-end",
					"justifyContent": "end",
					"gap": "none",
					"wrap": "wrap"
				},
				"parentName": "CaseInfoFlexContainer",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "insert",
				"name": "CreatePaidDocumentsButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(CreatePaidDocumentsButton_caption)#",
					"color": "default",
					"disabled": false,
					"size": "small",
					"iconPosition": "right-icon",
					"icon": "document-button-icon",
					"menuItems": [],
					"clickMode": "default",
					"visible": "$IsCreatePaidDocumentsButtonVisible",
					"clicked": {
						"request": "edl.CreatePaidDocumentsClickRequest"
					},
					"layoutConfig": {}
				},
				"parentName": "CreatePaidDocumentsFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcRefusalReason",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.BtcRefusalReason",
					"labelPosition": "auto",
					"control": "$BtcRefusalReason",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "ClosureAndFeedbackFieldsContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "OrderDocumentLinksListExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(OrderDocumentLinksListExpansionPanel_title)#",
					"toggleType": "default",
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
				"parentName": "ClosureAndFeedbackTab",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "OrderDocumentLinksListGridContainer",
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
					},
					"alignItems": "stretch"
				},
				"parentName": "OrderDocumentLinksListExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "OrderDocumentLinksListGridDetail",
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
							"selection": false,
							"numeration": false
						},
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					},
					"items": "$OrderDocumentLinksList",
					"activeRow": "$OrderDocumentLinksList_ActiveRow",
					"selectionState": "$OrderDocumentLinksList_SelectionState",
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "OrderDocumentLinksListGridDetailDS_Id",
					"columns": [
						{
							"id": "5adb7053-6833-246f-5bdf-2b475c3d3412",
							"code": "OrderDocumentLinksListGridDetailDS_DocumentNumber",
							"caption": "#ResourceString(OrderDocumentLinksListGridDetailDS_DocumentNumber)#",
							"dataValueType": 28,
							"width": 344
						},
						{
							"id": "7db7c48c-283c-c20f-6320-f536844b1f2d",
							"code": "OrderDocumentLinksListGridDetailDS_EdlFileExtension",
							"caption": "#ResourceString(OrderDocumentLinksListGridDetailDS_EdlFileExtension)#",
							"dataValueType": 10,
							"width": 283
						},
						{
							"id": "b65c17e0-b42f-2d63-d1cc-387efd30893c",
							"code": "OrderDocumentLinksListGridDetailDS_DocumentEdlIsSettingsModified",
							"caption": "#ResourceString(OrderDocumentLinksListGridDetailDS_DocumentEdlIsSettingsModified)#",
							"dataValueType": 12,
							"width": 162
						}
					],
					"rowToolbarItems": [
						{
							"type": "crt.MenuItem",
							"caption": "$OrderDocumentLinksList.OrderDocumentLinksListGridDetailDS_EdlFileExtension | edl.GetFileMenuItemCaptionConverter",
							"icon": "document-button-icon",
							"clicked": {
								"request": "edl.GetFileClickRequest",
								"params": {
									"recordId": "$OrderDocumentLinksList.OrderDocumentLinksListGridDetailDS_Id",
									"link": "$OrderDocumentLinksList.OrderDocumentLinksListGridDetailDS_Name"
								}
							}
						}
					],
					"placeholder": false
				},
				"parentName": "OrderDocumentLinksListGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "EmailActivitiesExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(EmailActivitiesExpansionPanel_title)#",
					"toggleType": "default",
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
				"parentName": "CaseGeneralInfoTab",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "EmailActivitiesToolsContainer",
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
				"parentName": "EmailActivitiesExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "EmailActivitiesToolsFlexContainer",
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
				"parentName": "EmailActivitiesToolsContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "EmailActivitiesRefreshButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(EmailActivitiesRefreshButton_caption)#",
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
							"dataSourceName": "EmailActivitiesListDS"
						}
					},
					"visible": true,
					"clickMode": "default"
				},
				"parentName": "EmailActivitiesToolsFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "EmailActivitiesSettingsButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "EmailActivitiesToolsFlexContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_95jpjbj",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "EmailActivitiesList"
						}
					}
				},
				"parentName": "EmailActivitiesSettingsButton",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_2kbro22",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "Activity"
						}
					}
				},
				"parentName": "EmailActivitiesSettingsButton",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "EmailActivitiesListContainer",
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
				"parentName": "EmailActivitiesExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "EmailActivitiesList",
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
							"selection": false,
							"numeration": false
						},
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					},
					"items": "$GridDetail_nx11rzd",
					"activeRow": "$GridDetail_nx11rzd_ActiveRow",
					"selectionState": "$GridDetail_nx11rzd_SelectionState",
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "EmailActivitiesListDS_Id",
					"columns": [
						{
							"id": "4e4874d6-0ae6-439b-f460-d75036f39ea6",
							"code": "EmailActivitiesListDS_Title",
							"caption": "#ResourceString(EmailActivitiesListDS_Title)#",
							"dataValueType": 30
						},
						{
							"id": "eea55579-562e-f314-aafb-1256dd9455dc",
							"code": "EmailActivitiesListDS_SendDate",
							"path": "SendDate",
							"caption": "#ResourceString(EmailActivitiesListDS_SendDate)#",
							"dataValueType": 7
						},
						{
							"id": "36eef2b8-879f-6c98-21a1-4b89b8285690",
							"code": "EmailActivitiesListDS_Status",
							"path": "Status",
							"caption": "#ResourceString(EmailActivitiesListDS_Status)#",
							"dataValueType": 10,
							"referenceSchemaName": "ActivityStatus"
						}
					]
				},
				"parentName": "EmailActivitiesListContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CallsExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(CallsActivitiesExpansionPanel_title)#",
					"toggleType": "default",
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
				"parentName": "CaseGeneralInfoTab",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "GridContainer_zdqh4am",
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
				"parentName": "CallsExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CallsToolsFlexContainer",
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
				"parentName": "GridContainer_zdqh4am",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CallsRefreshButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(CallsRefreshButton_caption)#",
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
							"dataSourceName": "CallsListDS"
						}
					},
					"visible": true,
					"clickMode": "default"
				},
				"parentName": "CallsToolsFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CallsSettingsButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "CallsToolsFlexContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_s6homxs",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "CallsList"
						}
					}
				},
				"parentName": "CallsSettingsButton",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_t98peyp",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "Call"
						}
					}
				},
				"parentName": "CallsSettingsButton",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "CallsSearchFilter",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_placeholder)#",
					"iconOnly": true,
					"_filterOptions": {
						"expose": [
							{
								"attribute": "CallsSearchFilter_GridDetail_u3oat6y",
								"converters": [
									{
										"converter": "crt.SearchFilterAttributeConverter",
										"args": [
											"GridDetail_u3oat6y"
										]
									}
								]
							}
						],
						"from": [
							"CallsSearchFilter_SearchValue",
							"CallsSearchFilter_FilteredColumnsGroups"
						]
					}
				},
				"parentName": "CallsToolsFlexContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "CallsListContainer",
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
				"parentName": "CallsExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CallsList",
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
							"selection": false,
							"numeration": false
						},
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					},
					"items": "$GridDetail_u3oat6y",
					"activeRow": "$GridDetail_u3oat6y_ActiveRow",
					"selectionState": "$GridDetail_u3oat6y_SelectionState",
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "CallsListDS_Id",
					"columns": [
						{
							"id": "5694585a-c5bc-7874-aaa4-103c01bebc4f",
							"code": "CallsListDS_Caption",
							"caption": "#ResourceString(CallsListDS_Caption)#",
							"dataValueType": 28
						}
					]
				},
				"parentName": "CallsListContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "move",
				"name": "Contact",
				"parentName": "CaseInfoFlexContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "move",
				"name": "Account",
				"parentName": "CaseInfoFlexContainer",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "move",
				"name": "CaseGeneralInfoTab",
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "move",
				"name": "ClosureAndFeedbackTab",
				"parentName": "Tabs",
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
					"CreatedBy": {
						"modelConfig": {
							"path": "PDS.CreatedBy"
						}
					},
					"BtcOrder": {
						"modelConfig": {
							"path": "PDS.BtcOrder"
						}
					},
					"BtcRefusalReason": {
						"modelConfig": {
							"path": "PDS.BtcRefusalReason"
						}
					},
					"GridDetail_u3oat6y": {
						"isCollection": true,
						"modelConfig": {
							"path": "CallsListDS",
							"filterAttributes": [
								{
									"name": "CallsSearchFilter_GridDetail_u3oat6y",
									"loadOnChange": true
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"CallsListDS_Caption": {
									"modelConfig": {
										"path": "CallsListDS.Caption"
									}
								},
								"CallsListDS_Id": {
									"modelConfig": {
										"path": "CallsListDS.Id"
									}
								}
							}
						}
					},
					"BtcIsDebitory": {
						"modelConfig": {
							"path": "PDS.BtcIsDebitory"
						}
					},
					"GridDetail_nx11rzd": {
						"isCollection": true,
						"modelConfig": {
							"path": "EmailActivitiesListDS",
							"filterAttributes": [
								{
									"loadOnChange": true,
									"name": "GridDetail_nx11rzd_PredefinedFilter"
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"EmailActivitiesListDS_Title": {
									"modelConfig": {
										"path": "EmailActivitiesListDS.Title"
									}
								},
								"EmailActivitiesListDS_SendDate": {
									"modelConfig": {
										"path": "EmailActivitiesListDS.SendDate"
									}
								},
								"EmailActivitiesListDS_Status": {
									"modelConfig": {
										"path": "EmailActivitiesListDS.Status"
									}
								},
								"EmailActivitiesListDS_Id": {
									"modelConfig": {
										"path": "EmailActivitiesListDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_nx11rzd_PredefinedFilter": {
						"value": {
							"items": {
								"e4236916-e5ba-480b-aa04-b6a4d9e676e1": {
									"filterType": 4,
									"comparisonType": 3,
									"isEnabled": true,
									"trimDateTimeParameterToDate": false,
									"leftExpression": {
										"expressionType": 0,
										"columnPath": "Type"
									},
									"isAggregative": false,
									"dataValueType": 10,
									"referenceSchemaName": "ActivityType",
									"rightExpressions": [
										{
											"expressionType": 2,
											"parameter": {
												"dataValueType": 10,
												"value": {
													"Name": "Е-mail",
													"Id": "e2831dec-cfc0-df11-b00f-001d60e938c6",
													"value": "e2831dec-cfc0-df11-b00f-001d60e938c6",
													"displayValue": "Е-mail"
												}
											}
										}
									]
								}
							},
							"logicalOperation": 0,
							"isEnabled": true,
							"filterType": 6,
							"rootSchemaName": "Activity"
						}
					},
					"PageParameter_QueueItem": {
						"modelConfig": {
							"path": "PageParameters.QueueItem"
						}
					},
					"PageParameters_IsCurrentUserAdmin": {
						"modelConfig": {
							"path": "PageParameters.IsCurrentUserAdmin"
						}
					},
					"IsCreatePaidDocumentsButtonVisible": {
						"value": false
					},
					"OrderDocumentLinksList": {
						"isCollection": true,
						"modelConfig": {
							"path": "OrderDocumentLinksListGridDetailDS",
							"filterAttributes": [
								{
									"loadOnChange": true,
									"name": "OrderDocumentLinksList_Filter"
								}
							],
							"sortingConfig": {
								"default": [
									{
										"direction": "asc",
										"columnName": "Name"
									}
								]
							}
						},
						"viewModelConfig": {
							"attributes": {
								"OrderDocumentLinksListGridDetailDS_DocumentNumber": {
									"modelConfig": {
										"path": "OrderDocumentLinksListGridDetailDS.DocumentNumber"
									}
								},
								"OrderDocumentLinksListGridDetailDS_EdlFileExtension": {
									"modelConfig": {
										"path": "OrderDocumentLinksListGridDetailDS.EdlFileExtension"
									}
								},
								"OrderDocumentLinksListGridDetailDS_DocumentEdlIsSettingsModified": {
									"modelConfig": {
										"path": "OrderDocumentLinksListGridDetailDS.DocumentEdlIsSettingsModified"
									}
								},
								"OrderDocumentLinksListGridDetailDS_Id": {
									"modelConfig": {
										"path": "OrderDocumentLinksListGridDetailDS.Id"
									}
								},
								"OrderDocumentLinksListGridDetailDS_Name": {
									"modelConfig": {
										"path": "OrderDocumentLinksListGridDetailDS.Name"
									}
								}
							}
						}
					},
					"OrderDocumentLinksList_Filter": {
						"value": null
					}
				}
			},
			{
				"operation": "merge",
				"path": [
					"attributes",
					"CaseLifecycleList",
					"modelConfig"
				],
				"values": {
					"filterAttributes": [
						{
							"name": "CaseLifecycleSearchFilter_CaseLifecycleList",
							"loadOnChange": true
						}
					]
				}
			},
			{
				"operation": "merge",
				"path": [
					"attributes",
					"SubordinateCasesList",
					"modelConfig"
				],
				"values": {
					"filterAttributes": [
						{
							"name": "SubordinateCasesSearchFilter_SubordinateCasesList",
							"loadOnChange": true
						}
					]
				}
			},
			{
				"operation": "merge",
				"path": [
					"attributes",
					"ActivitiesList",
					"modelConfig",
					"sortingConfig"
				],
				"values": {
					"default": [
						{
							"direction": "asc",
							"columnName": "Title"
						}
					]
				}
			},
			{
				"operation": "merge",
				"path": [
					"attributes",
					"KnowledgeBaseArticlesList",
					"modelConfig"
				],
				"values": {
					"filterAttributes": [
						{
							"loadOnChange": true,
							"name": "KnowledgeBaseArticlesList_PredefinedFilter"
						},
						{
							"name": "KnowledgeBaseArticlesSearchFilter_KnowledgeBaseArticlesList",
							"loadOnChange": true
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
					"CallsListDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "Call",
							"attributes": {
								"Caption": {
									"path": "Caption"
								}
							}
						}
					},
					"EmailActivitiesListDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "Activity",
							"attributes": {
								"Title": {
									"path": "Title"
								},
								"SendDate": {
									"path": "SendDate"
								},
								"Status": {
									"path": "Status"
								}
							}
						}
					},
					"OrderDocumentLinksListGridDetailDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "DocumentFile",
							"attributes": {
								"DocumentNumber": {
									"type": "ForwardReference",
									"path": "Document.Number"
								},
								"DocumentEdlIsSettingsModified": {
									"type": "ForwardReference",
									"path": "Document.EdlIsSettingsModified"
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
					"CallsListDS": [
						{
							"attributePath": "Case",
							"relationPath": "PDS.Id"
						}
					],
					"EmailActivitiesListDS": [
						{
							"attributePath": "Case",
							"relationPath": "PDS.Id"
						}
					],
					"OrderDocumentLinksListGridDetailDS": [
						{
							"attributePath": "Document.Order",
							"relationPath": "PDS.BtcOrder"
						}
					]
				}
			}
		]/**SCHEMA_MODEL_CONFIG_DIFF*/,
		handlers: /**SCHEMA_HANDLERS*/expertus.ui.pages.Cases_FormPage()/**SCHEMA_HANDLERS*/,
		converters: /**SCHEMA_CONVERTERS*/expertus.ui.converters.Cases_FormPage_Converters()/**SCHEMA_CONVERTERS*/,
		validators: /**SCHEMA_VALIDATORS*/{}/**SCHEMA_VALIDATORS*/
	};
});