define("Contacts_FormPage", /**SCHEMA_DEPS*/["@expertus"]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/(expertus)/**SCHEMA_ARGS*/ {
	return {
		viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"name": "CardContentWrapper",
				"values": {
					"alignItems": "stretch"
				}
			},
			{
				"operation": "remove",
				"name": "LeadConversionScore"
			},
			{
				"operation": "remove",
				"name": "Account"
			},
			{
				"operation": "remove",
				"name": "addRecord_oz5z1xx"
			},
			{
				"operation": "remove",
				"name": "JobTitle"
			},
			{
				"operation": "merge",
				"name": "AccountInfoContainer",
				"values": {
					"visible": true,
					"alignItems": "stretch"
				}
			},
			{
				"operation": "remove",
				"name": "AccountInfoExpansionPanel"
			},
			{
				"operation": "remove",
				"name": "AccountInfoToolsContainer"
			},
			{
				"operation": "remove",
				"name": "AccountInfoToolsFlexContainer"
			},
			{
				"operation": "remove",
				"name": "AccountInfoFieldContainer"
			},
			{
				"operation": "remove",
				"name": "AccountCompactProfile"
			},
			{
				"operation": "remove",
				"name": "AccountWeb"
			},
			{
				"operation": "remove",
				"name": "AccountCategory"
			},
			{
				"operation": "remove",
				"name": "AccountIndustry"
			},
			{
				"operation": "remove",
				"name": "Type"
			},
			{
				"operation": "remove",
				"name": "Owner"
			},
			{
				"operation": "remove",
				"name": "addRecord_e9kbl5o"
			},
			{
				"operation": "remove",
				"name": "Dear"
			},
			{
				"operation": "remove",
				"name": "Gender"
			},
			{
				"operation": "remove",
				"name": "SalutationType"
			},
			{
				"operation": "remove",
				"name": "Language"
			},
			{
				"operation": "merge",
				"name": "AddressExpansionPanel",
				"values": {
					"expanded": false
				}
			},
			{
				"operation": "merge",
				"name": "AddressList",
				"values": {
					"features": {
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					}
				}
			},
			{
				"operation": "merge",
				"name": "CareerExpansionPanel",
				"values": {
					"expanded": false
				}
			},
			{
				"operation": "merge",
				"name": "CareerList",
				"values": {
					"columns": [
						{
							"id": "5f12a33b-1971-47cf-2291-9b8226ddbb38",
							"code": "CareerListDS_Account",
							"path": "Account",
							"caption": "#ResourceString(CareerListDS_Account)#",
							"dataValueType": 10,
							"referenceSchemaName": "Account"
						},
						{
							"id": "f56f5260-89c1-3146-4c80-85eaf323e05f",
							"code": "CareerListDS_JobTitle",
							"path": "JobTitle",
							"caption": "#ResourceString(CareerListDS_JobTitle)#",
							"dataValueType": 28,
							"width": 198
						},
						{
							"id": "0dd47d4d-d884-9c16-8969-92281abb7b0a",
							"code": "CareerListDS_Primary",
							"path": "Primary",
							"caption": "#ResourceString(CareerListDS_Primary)#",
							"dataValueType": 12
						},
						{
							"id": "b3aecd98-0d92-2fdf-d5bf-d6293f4e879d",
							"code": "CareerListDS_Current",
							"path": "Current",
							"caption": "#ResourceString(CareerListDS_Current)#",
							"dataValueType": 12,
							"width": 114
						},
						{
							"id": "fc22e37c-73b7-38c1-a1a7-0de6d61367dc",
							"code": "CareerListDS_StartDate",
							"path": "StartDate",
							"caption": "#ResourceString(CareerListDS_StartDate)#",
							"dataValueType": 8,
							"width": 188.99573516845703
						}
					]
				}
			},
			{
				"operation": "remove",
				"name": "TimelineTile_Email"
			},
			{
				"operation": "remove",
				"name": "TimelineTile_Task"
			},
			{
				"operation": "remove",
				"name": "TimelineTile_Call"
			},
			{
				"operation": "remove",
				"name": "TimelineTile_SysFile"
			},
			{
				"operation": "remove",
				"name": "TimelineTile_Feed"
			},
			{
				"operation": "remove",
				"name": "TimelineTile_OmniChat"
			},
			{
				"operation": "remove",
				"name": "TimelineTile_lqwhhsr"
			},
			{
				"operation": "remove",
				"name": "TimelineTile_lj44neu"
			},
			{
				"operation": "remove",
				"name": "TimelineTile_rh2w0hw"
			},
			{
				"operation": "remove",
				"name": "TimelineTile_07mbaeo"
			},
			{
				"operation": "remove",
				"name": "SalesTab"
			},
			{
				"operation": "remove",
				"name": "OrderExpansionPanel"
			},
			{
				"operation": "remove",
				"name": "OrderToolsContainer"
			},
			{
				"operation": "remove",
				"name": "OrderToolsFlexContainer"
			},
			{
				"operation": "remove",
				"name": "OrderAddButton"
			},
			{
				"operation": "remove",
				"name": "OrderRefreshButton"
			},
			{
				"operation": "remove",
				"name": "OrderSettingsButton"
			},
			{
				"operation": "remove",
				"name": "OrderExportDataButton"
			},
			{
				"operation": "remove",
				"name": "OrderImportDataButton"
			},
			{
				"operation": "remove",
				"name": "OrderSearchFilter"
			},
			{
				"operation": "remove",
				"name": "OrderListContainer"
			},
			{
				"operation": "remove",
				"name": "OrderList"
			},
			{
				"operation": "remove",
				"name": "MrktLeadExpansionPanel"
			},
			{
				"operation": "remove",
				"name": "MrktLeadToolsContainer"
			},
			{
				"operation": "remove",
				"name": "MrktLeadToolsFlexContainer"
			},
			{
				"operation": "remove",
				"name": "CreateLeadButton"
			},
			{
				"operation": "remove",
				"name": "MrktLeadRefreshButton"
			},
			{
				"operation": "remove",
				"name": "GridDetailSettingsBtn_icmycs2"
			},
			{
				"operation": "remove",
				"name": "MrktLeadExportDataButton"
			},
			{
				"operation": "remove",
				"name": "MrktLeadImportDataButton"
			},
			{
				"operation": "remove",
				"name": "MrktLeadSearchFilter"
			},
			{
				"operation": "remove",
				"name": "MrktLeadListContainer"
			},
			{
				"operation": "remove",
				"name": "MrktLeadList"
			},
			{
				"operation": "remove",
				"name": "MarketingFieldsContainer"
			},
			{
				"operation": "remove",
				"name": "CustomerNeed"
			},
			{
				"operation": "remove",
				"name": "RegisterMethod"
			},
			{
				"operation": "remove",
				"name": "Channel"
			},
			{
				"operation": "remove",
				"name": "Source"
			},
			{
				"operation": "merge",
				"name": "SubmittedFormExpansionPanel",
				"values": {
					"expanded": false,
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				}
			},
			{
				"operation": "merge",
				"name": "WebSessionExpansionPanel",
				"values": {
					"expanded": false,
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					}
				}
			},
			{
				"operation": "merge",
				"name": "BulkEmailExpansionPanel",
				"values": {
					"expanded": false,
					"layoutConfig": {
						"column": 1,
						"row": 5,
						"colSpan": 1,
						"rowSpan": 1
					}
				}
			},
			{
				"operation": "merge",
				"name": "WebActionExpansionPanel",
				"values": {
					"expanded": false,
					"layoutConfig": {
						"column": 1,
						"row": 4,
						"colSpan": 1,
						"rowSpan": 1
					}
				}
			},
			{
				"operation": "merge",
				"name": "EventExpansionPanel",
				"values": {
					"expanded": false,
					"layoutConfig": {
						"column": 1,
						"row": 6,
						"colSpan": 1,
						"rowSpan": 1
					}
				}
			},
			{
				"operation": "merge",
				"name": "CampaignExpansionPanel",
				"values": {
					"expanded": false,
					"layoutConfig": {
						"column": 1,
						"row": 7,
						"colSpan": 1,
						"rowSpan": 1
					}
				}
			},
			{
				"operation": "insert",
				"name": "Button_dv19te7",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(Button_dv19te7_caption)#",
					"color": "default",
					"disabled": false,
					"size": "large",
					"iconPosition": "only-icon",
					"visible": true,
					"icon": "process-button-icon",
					"menuItems": [],
					"clickMode": "menu"
				},
				"parentName": "ActionButtonsContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "MenuItem_6cirp0b",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(MenuItem_6cirp0b_caption)#",
					"visible": true,
					"clicked": {
						"request": "crt.RunBusinessProcessRequest",
						"params": {
							"processName": "EdlId3ChangeContactEmailProcess",
							"processRunType": "ForTheSelectedPage",
							"recordIdProcessParameterName": "ContactId"
						}
					}
				},
				"parentName": "Button_dv19te7",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "MenuItem_pg38ldj",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(MenuItem_pg38ldj_caption)#",
					"visible": true,
					"clicked": {
						"request": "crt.RunBusinessProcessRequest",
						"params": {
							"processName": "EdlCreateContactCase",
							"processRunType": "ForTheSelectedPage",
							"recordIdProcessParameterName": "ContactId"
						}
					}
				},
				"parentName": "Button_dv19te7",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "Button_3txlj2v",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(Button_3txlj2v_caption)#",
					"color": "default",
					"disabled": false,
					"size": "large",
					"iconPosition": "only-icon",
					"visible": true,
					"icon": "relationship-button-icon",
					"clicked": {
						"request": "crt.ShowRelationshipsRequest",
						"params": {
							"entityName": "Contact",
							"recordId": "$Id"
						}
					},
					"clickMode": "default"
				},
				"parentName": "ActionButtonsContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "Type",
				"values": {
					"layoutConfig": {},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.Type",
					"labelPosition": "auto",
					"control": "$Type",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"placeholder": "#ResourceString(Type_placeholder)#",
					"tooltip": "",
					"readonly": true
				},
				"parentName": "SideAreaProfileFieldFlexContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "Job",
				"values": {
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.Job",
					"labelPosition": "auto",
					"control": "$Job",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": []
				},
				"parentName": "SideAreaProfileFieldFlexContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "addRecord_1ewoxys",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_1ewoxys_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "Job",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "EdlIsMobilePhoneVerified",
				"values": {
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.PDS_EdlIsMobilePhoneVerified_uh9kjwg",
					"labelPosition": "auto",
					"control": "$PDS_EdlIsMobilePhoneVerified_uh9kjwg",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "SideAreaProfileFieldFlexContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "AccountContainerGrid",
				"values": {
					"layoutConfig": {
						"column": 1,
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
					},
					"alignItems": "stretch"
				},
				"parentName": "AccountInfoContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "Account",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.Account",
					"labelPosition": "above",
					"control": "$Account",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"placeholder": "#ResourceString(Account_placeholder)#",
					"tooltip": "",
					"readonly": false
				},
				"parentName": "AccountContainerGrid",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "addRecord_oz5z1xx",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_oz5z1xx_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "Account",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "AccountInfoExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(AccountInfoExpansionPanel_title)#",
					"toggleType": "material",
					"togglePosition": "after",
					"expanded": true,
					"labelColor": "#0D2E4E",
					"fullWidthHeader": false,
					"titleWidth": 20,
					"visible": false,
					"padding": {
						"top": "none",
						"bottom": "none",
						"left": "none",
						"right": "none"
					},
					"alignItems": "stretch"
				},
				"parentName": "AccountContainerGrid",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "AccountInfoToolsContainer",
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
				"parentName": "AccountInfoExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "AccountInfoToolsFlexContainer",
				"values": {
					"type": "crt.FlexContainer",
					"direction": "row",
					"gap": "none",
					"items": [],
					"layoutConfig": {
						"colSpan": 1,
						"column": 1,
						"row": 1,
						"rowSpan": 1
					}
				},
				"parentName": "AccountInfoToolsContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "AccountInfoFieldContainer",
				"values": {
					"type": "crt.FlexContainer",
					"direction": "column",
					"items": [],
					"fitContent": true,
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"justifyContent": "start",
					"alignItems": "stretch",
					"gap": "none",
					"wrap": "nowrap"
				},
				"parentName": "AccountInfoExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "AccountCompactProfile",
				"values": {
					"layoutConfig": {},
					"type": "crt.AccountCompactProfile",
					"referenceColumn": "$Account",
					"readonly": true
				},
				"parentName": "AccountInfoFieldContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "AccountType",
				"values": {
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_AccountType",
					"ariaLabel": "#ResourceString(ComboBox_isbtgzn_ariaLabel)#",
					"isAddAllowed": true,
					"showValueAsLink": true,
					"labelPosition": "above",
					"controlActions": [],
					"listActions": [],
					"tooltip": "",
					"readonly": true,
					"control": "$PDS_AccountType"
				},
				"parentName": "AccountInfoFieldContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "addRecord_ag9e6f0",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_ag9e6f0_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "AccountType",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "AccountPhone",
				"values": {
					"type": "crt.PhoneInput",
					"label": "$Resources.Strings.PDS_AccountPhone",
					"control": "$PDS_AccountPhone",
					"placeholder": "",
					"tooltip": "",
					"readonly": true,
					"multiline": false,
					"labelPosition": "above"
				},
				"parentName": "AccountInfoFieldContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridContainer_ein3l9d",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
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
				"parentName": "ContactInfoFieldsContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcCorporateClient",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.PDS_BtcCorporateClient_7i5vfsr",
					"labelPosition": "above",
					"control": "$PDS_BtcCorporateClient_7i5vfsr",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_ein3l9d",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcLPR",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.PDS_BtcLPR_f5n2ry5",
					"labelPosition": "above",
					"control": "$PDS_BtcLPR_f5n2ry5",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_ein3l9d",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "BtcEmailVerified",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.PDS_BtcEmailVerified_7bbq61z",
					"labelPosition": "above",
					"control": "$PDS_BtcEmailVerified_7bbq61z",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_ein3l9d",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "BtcEmailVerification",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcEmailVerification_49tgtg8",
					"labelPosition": "above",
					"control": "$PDS_BtcEmailVerification_49tgtg8",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_ein3l9d",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "BtcContactNote",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 2,
						"rowSpan": 2
					},
					"type": "crt.Input",
					"multiline": true,
					"label": "$Resources.Strings.PDS_BtcContactNote_togd5yc",
					"labelPosition": "above",
					"control": "$PDS_BtcContactNote_togd5yc",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_ein3l9d",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "GridContainer_nlwmlul",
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
					"padding": {
						"top": "medium",
						"right": "large",
						"bottom": "medium",
						"left": "large"
					},
					"color": "primary",
					"borderRadius": "medium",
					"visible": true,
					"alignItems": "stretch"
				},
				"parentName": "ContactInfoFieldsContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "Label_ve9qrcb",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Label",
					"caption": "#MacrosTemplateString(#ResourceString(Label_ve9qrcb_caption)#)#",
					"labelType": "headline-3",
					"labelThickness": "semibold",
					"labelEllipsis": false,
					"labelColor": "auto",
					"labelBackgroundColor": "transparent",
					"labelTextAlign": "start",
					"visible": true
				},
				"parentName": "GridContainer_nlwmlul",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcBitrixId",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcBitrixId_gkocpnt",
					"labelPosition": "above",
					"control": "$PDS_BtcBitrixId_gkocpnt",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_nlwmlul",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "BtcPINCode",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcPINCode_avfljs6",
					"labelPosition": "above",
					"control": "$PDS_BtcPINCode_avfljs6",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_nlwmlul",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "BtcIPN",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 4,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcIPN_8qwftnl",
					"labelPosition": "above",
					"control": "$PDS_BtcIPN_8qwftnl",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_nlwmlul",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "GridContainer_3sx7osq",
				"values": {
					"type": "crt.GridContainer",
					"columns": [
						"minmax(32px, 1fr)",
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
				"parentName": "GeneralInfoTab",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "DoNotUseEmail",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.PDS_DoNotUseEmail_t8msrrj",
					"labelPosition": "above",
					"control": "$PDS_DoNotUseEmail_t8msrrj",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_3sx7osq",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "DoNotUseSms",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.PDS_DoNotUseSms_vylztea",
					"labelPosition": "above",
					"control": "$PDS_DoNotUseSms_vylztea",
					"readonly": true,
					"visible": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_3sx7osq",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "Checkbox_bsmnt3b",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.PDS_DoNotUseCall_f6ldmbw",
					"labelPosition": "above",
					"control": "$PDS_DoNotUseCall_f6ldmbw",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_3sx7osq",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "Checkbox_zndefkh",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.PDS_DoNotUseMail_7s18qqi",
					"labelPosition": "above",
					"control": "$PDS_DoNotUseMail_7s18qqi",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_3sx7osq",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "AppealsTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(TabContainer_5cj6ifk_caption)#",
					"iconPosition": "only-text",
					"visible": true
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridContainer_5z8pwfb",
				"values": {
					"type": "crt.GridContainer",
					"items": [],
					"rows": "minmax(32px, max-content)",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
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
				"parentName": "AppealsTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcCaseCategory",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcCaseCategory_d3vyf1v",
					"labelPosition": "above",
					"control": "$PDS_BtcCaseCategory_d3vyf1v",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_5z8pwfb",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "addRecord_72nrv0p",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_72nrv0p_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcCaseCategory",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcSymptoms",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 3,
						"rowSpan": 3
					},
					"type": "crt.Input",
					"multiline": true,
					"label": "$Resources.Strings.PDS_BtcSymptoms_mx74q7g",
					"labelPosition": "above",
					"control": "$PDS_BtcSymptoms_mx74q7g",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_5z8pwfb",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "BtcServiceItem",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcServiceItem_w8s7rqj",
					"labelPosition": "above",
					"control": "$PDS_BtcServiceItem_w8s7rqj",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "SelectionWindow",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_5z8pwfb",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "addRecord_cviodu7",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_cviodu7_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcServiceItem",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcOrder",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcOrder_vhlolwe",
					"labelPosition": "above",
					"control": "$PDS_BtcOrder_vhlolwe",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "SelectionWindow"
				},
				"parentName": "GridContainer_5z8pwfb",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "addRecord_d2f52iv",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_d2f52iv_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcOrder",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CasesExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(CasesExpansionPanel_title)#",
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
					"visible": true,
					"layoutConfig": {}
				},
				"parentName": "AppealsTab",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "CasesToolsContainer",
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
				"parentName": "CasesExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CasesToolsFlexContainer",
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
				"parentName": "CasesToolsContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CasesAddButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(CasesAddButton_caption)#",
					"icon": "add-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.CreateRecordRequest",
						"params": {
							"entityName": "Case",
							"defaultValues": [
								{
									"attributeName": "Contact",
									"value": "$Id"
								}
							]
						}
					},
					"visible": true,
					"clickMode": "default"
				},
				"parentName": "CasesToolsFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CasesRefreshButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(CasesRefreshButton_caption)#",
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
							"dataSourceName": "CasesListDS"
						}
					},
					"visible": true,
					"clickMode": "default"
				},
				"parentName": "CasesToolsFlexContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "CasesSettingsButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(CasesSettingsButton_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": [],
					"visible": true
				},
				"parentName": "CasesToolsFlexContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "CasesExportDataButton",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(CasesExportDataButton_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "CasesList"
						}
					},
					"visible": true
				},
				"parentName": "CasesSettingsButton",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CasesImportDataButton",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(CasesImportDataButton_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "Case"
						}
					},
					"visible": true
				},
				"parentName": "CasesSettingsButton",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "CasesSearchFilter",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(CasesSearchFilter_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"CasesList"
					]
				},
				"parentName": "CasesToolsFlexContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "CasesListContainer",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax( 32px, 32px)",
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
				"parentName": "CasesExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CasesList",
				"values": {
					"type": "crt.DataGrid",
					"layoutConfig": {
						"colSpan": 2,
						"column": 1,
						"row": 1,
						"rowSpan": 6
					},
					"visible": true,
					"items": "$CasesList",
					"primaryColumnName": "CasesListDS_Id",
					"columns": [
						{
							"id": "7e6dfd3c-b4a5-67f8-c43f-49034ad0c1e8",
							"code": "CasesListDS_Number",
							"caption": "#ResourceString(CasesListDS_Number)#",
							"dataValueType": 27,
							"width": 172.99857330322266
						},
						{
							"id": "41b53f0c-7a90-4d34-6a57-665ebac31132",
							"code": "CasesListDS_Subject",
							"path": "Subject",
							"caption": "#ResourceString(CasesListDS_Subject)#",
							"dataValueType": 30,
							"width": 422
						},
						{
							"id": "57616636-626b-af86-24b1-b25f38cc47d6",
							"code": "CasesListDS_RegisteredOn",
							"path": "RegisteredOn",
							"caption": "#ResourceString(CasesListDS_RegisteredOn)#",
							"dataValueType": 7
						},
						{
							"id": "c1ee90ca-c7de-9a16-507b-ed678bb39e7f",
							"code": "CasesListDS_Status",
							"path": "Status",
							"caption": "#ResourceString(CasesListDS_Status)#",
							"dataValueType": 10,
							"referenceSchemaName": "CaseStatus",
							"width": 158.99999237060547
						},
						{
							"id": "4a686e65-bdde-c109-a922-8363e1cc8d4f",
							"code": "CasesListDS_ClosureDate",
							"path": "ClosureDate",
							"caption": "#ResourceString(CasesListDS_ClosureDate)#",
							"dataValueType": 7
						}
					],
					"features": {
						"editable": {
							"enable": false,
							"itemsCreation": false
						},
						"rows": {
							"selection": {
								"enable": true,
								"multiple": true
							}
						}
					},
					"fitContent": true
				},
				"parentName": "CasesListContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "LeadsTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(TabContainer_vr5lb2g_caption)#",
					"iconPosition": "only-text",
					"visible": true
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "ExpansionPanel_h92r5j6",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ExpansionPanel_h92r5j6_title)#",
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
				"parentName": "LeadsTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_d3nr72k",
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
					},
					"alignItems": "stretch"
				},
				"parentName": "ExpansionPanel_h92r5j6",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_m876sex",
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
				"parentName": "GridContainer_d3nr72k",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_ysseu8u",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_ysseu8u_caption)#",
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
							"dataSourceName": "GridDetail_8j4v8leDS"
						}
					}
				},
				"parentName": "FlexContainer_m876sex",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_csjwzlz",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_csjwzlz_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "FlexContainer_m876sex",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_g9ket39",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_g9ket39_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_8j4v8le"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_csjwzlz",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_biphatc",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_biphatc_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "Lead"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_csjwzlz",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_qtludbo",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_qtludbo_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"GridDetail_8j4v8le"
					]
				},
				"parentName": "FlexContainer_m876sex",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridContainer_dct0t9z",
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
				"parentName": "ExpansionPanel_h92r5j6",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "LeadsList",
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
						},
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					},
					"items": "$GridDetail_8j4v8le",
					"activeRow": "$GridDetail_8j4v8le_ActiveRow",
					"selectionState": "$GridDetail_8j4v8le_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_8j4v8le_SelectionState"
					},
					"primaryColumnName": "GridDetail_8j4v8leDS_Id",
					"columns": [
						{
							"id": "5e6a2961-b0bf-e430-4696-01cf8fe90e45",
							"code": "GridDetail_8j4v8leDS_LeadType",
							"path": "LeadType",
							"caption": "#ResourceString(GridDetail_8j4v8leDS_LeadType)#",
							"dataValueType": 10,
							"referenceSchemaName": "LeadType",
							"width": 277
						},
						{
							"id": "c3aa05b7-32f4-5d56-2715-8ecdab60d8a7",
							"code": "GridDetail_8j4v8leDS_QualifyStatus",
							"path": "QualifyStatus",
							"caption": "#ResourceString(GridDetail_8j4v8leDS_QualifyStatus)#",
							"dataValueType": 10,
							"referenceSchemaName": "QualifyStatus",
							"width": 223
						},
						{
							"id": "0c1935bf-ada1-c426-f4d3-9809c38bfe68",
							"code": "GridDetail_8j4v8leDS_LeadTypeStatus",
							"path": "LeadTypeStatus",
							"caption": "#ResourceString(GridDetail_8j4v8leDS_LeadTypeStatus)#",
							"dataValueType": 10,
							"referenceSchemaName": "LeadTypeStatus",
							"width": 263
						}
					],
					"bulkActions": []
				},
				"parentName": "GridContainer_dct0t9z",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_8j4v8le_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_8j4v8le",
							"filters": "$GridDetail_8j4v8le | crt.ToCollectionFilters : 'GridDetail_8j4v8le' : $GridDetail_8j4v8le_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_8j4v8le_SelectionState"
						}
					}
				},
				"parentName": "LeadsList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_8j4v8le_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_8j4v8leDS",
							"filters": "$GridDetail_8j4v8le | crt.ToCollectionFilters : 'GridDetail_8j4v8le' : $GridDetail_8j4v8le_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_8j4v8le_SelectionState"
						}
					}
				},
				"parentName": "LeadsList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "UCDTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(TabContainer_52cu459_caption)#",
					"iconPosition": "only-text",
					"visible": true
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "UCDStatsContainer",
				"values": {
					"type": "crt.GridContainer",
					"items": [],
					"rows": "minmax(32px, max-content)",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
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
				"parentName": "UCDTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UCDClassicMetric",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.IndicatorWidget",
					"config": {
						"title": "#ResourceString(IndicatorWidget_ytvnynk_title)#",
						"data": {
							"providing": {
								"attribute": "IndicatorWidget_ytvnynk_Data",
								"schemaName": "Contact",
								"filters": {
									"filter": {
										"items": {},
										"logicalOperation": 0,
										"isEnabled": true,
										"filterType": 6,
										"rootSchemaName": "Contact"
									},
									"filterAttributes": []
								},
								"aggregation": {
									"column": {
										"orderDirection": 0,
										"orderPosition": -1,
										"isVisible": true,
										"expression": {
											"expressionType": 1,
											"functionArgument": {
												"expressionType": 0,
												"columnPath": "BtcClassicUcd"
											},
											"functionType": 2,
											"aggregationType": 2,
											"aggregationEvalType": 0
										}
									}
								},
								"dependencies": [
									{
										"attributePath": "Id",
										"relationPath": "PDS.Id"
									}
								]
							},
							"formatting": {
								"type": "number",
								"decimalSeparator": ",",
								"decimalPrecision": 0,
								"thousandSeparator": " "
							}
						},
						"dataSourceConfig": {
							"entitySchemaName": "Contact",
							"attributes": {
								"AccountIndustry": {
									"path": "Account.Industry",
									"type": "ForwardReference"
								},
								"AccountAccountCategory": {
									"path": "Account.AccountCategory",
									"type": "ForwardReference"
								},
								"AccountWeb": {
									"path": "Account.Web",
									"type": "ForwardReference"
								}
							}
						},
						"text": {
							"template": "#ResourceString(IndicatorWidget_ytvnynk_template)#",
							"metricMacros": "{0}",
							"fontSizeMode": "large"
						},
						"layout": {
							"color": "green"
						},
						"theme": "full-fill"
					},
					"sectionBindingColumnRecordId": "$Id",
					"visible": false
				},
				"parentName": "UCDStatsContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UCDHelpSystemsMetric",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.IndicatorWidget",
					"config": {
						"title": "#ResourceString(IndicatorWidget_g8a7e67_title)#",
						"data": {
							"providing": {
								"attribute": "IndicatorWidget_g8a7e67_Data",
								"schemaName": "Contact",
								"filters": {
									"filter": {
										"items": {},
										"logicalOperation": 0,
										"isEnabled": true,
										"filterType": 6,
										"rootSchemaName": "Contact"
									},
									"filterAttributes": []
								},
								"aggregation": {
									"column": {
										"orderDirection": 0,
										"orderPosition": -1,
										"isVisible": true,
										"expression": {
											"expressionType": 1,
											"functionArgument": {
												"expressionType": 0,
												"columnPath": "BtcUkdDovidkoviSyst"
											},
											"functionType": 2,
											"aggregationType": 2,
											"aggregationEvalType": 0
										}
									}
								},
								"dependencies": [
									{
										"attributePath": "Id",
										"relationPath": "PDS.Id"
									}
								]
							},
							"formatting": {
								"type": "number",
								"decimalSeparator": ",",
								"decimalPrecision": 0,
								"thousandSeparator": " "
							}
						},
						"dataSourceConfig": {
							"entitySchemaName": "Contact",
							"attributes": {
								"AccountIndustry": {
									"path": "Account.Industry",
									"type": "ForwardReference"
								},
								"AccountAccountCategory": {
									"path": "Account.AccountCategory",
									"type": "ForwardReference"
								},
								"AccountWeb": {
									"path": "Account.Web",
									"type": "ForwardReference"
								}
							}
						},
						"text": {
							"template": "#ResourceString(IndicatorWidget_g8a7e67_template)#",
							"metricMacros": "{0}",
							"fontSizeMode": "medium"
						},
						"layout": {
							"color": "blue"
						},
						"theme": "full-fill"
					},
					"sectionBindingColumnRecordId": "$Id",
					"visible": false
				},
				"parentName": "UCDStatsContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "UCDPeriodicaNonEducationMetric",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.IndicatorWidget",
					"config": {
						"title": "#ResourceString(UCDPeriodicaNonEducationMetric_title)#",
						"data": {
							"providing": {
								"attribute": "UCDPeriodicaNonEducationMetric_Data",
								"schemaName": "Contact",
								"filters": {
									"filter": {
										"items": {},
										"logicalOperation": 0,
										"isEnabled": true,
										"filterType": 6,
										"rootSchemaName": "Contact"
									},
									"filterAttributes": []
								},
								"aggregation": {
									"column": {
										"orderDirection": 0,
										"orderPosition": -1,
										"isVisible": true,
										"expression": {
											"expressionType": 1,
											"functionArgument": {
												"expressionType": 0,
												"columnPath": "BtcUkdPeriodycaNeOsvita"
											},
											"functionType": 2,
											"aggregationType": 2,
											"aggregationEvalType": 0
										}
									}
								},
								"dependencies": [
									{
										"attributePath": "Id",
										"relationPath": "PDS.Id"
									}
								]
							},
							"formatting": {
								"type": "number",
								"decimalSeparator": ",",
								"decimalPrecision": 0,
								"thousandSeparator": " "
							}
						},
						"dataSourceConfig": {
							"entitySchemaName": "Contact",
							"attributes": {
								"AccountIndustry": {
									"path": "Account.Industry",
									"type": "ForwardReference"
								},
								"AccountAccountCategory": {
									"path": "Account.AccountCategory",
									"type": "ForwardReference"
								},
								"AccountWeb": {
									"path": "Account.Web",
									"type": "ForwardReference"
								}
							}
						},
						"text": {
							"template": "#ResourceString(UCDPeriodicaNonEducationMetric_template)#",
							"metricMacros": "{0}",
							"fontSizeMode": "medium"
						},
						"layout": {
							"color": "violet"
						},
						"theme": "full-fill"
					},
					"sectionBindingColumnRecordId": "$Id",
					"visible": false
				},
				"parentName": "UCDStatsContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "UCDPeriodicaEducationMetric",
				"values": {
					"layoutConfig": {
						"column": 4,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.IndicatorWidget",
					"config": {
						"title": "#ResourceString(UCDPeriodicaEducationMetric_title)#",
						"data": {
							"providing": {
								"attribute": "UCDPeriodicaEducationMetric_Data",
								"schemaName": "Contact",
								"filters": {
									"filter": {
										"items": {},
										"logicalOperation": 0,
										"isEnabled": true,
										"filterType": 6,
										"rootSchemaName": "Contact"
									},
									"filterAttributes": []
								},
								"aggregation": {
									"column": {
										"orderDirection": 0,
										"orderPosition": -1,
										"isVisible": true,
										"expression": {
											"expressionType": 1,
											"functionArgument": {
												"expressionType": 0,
												"columnPath": "BtcUkdPeriodycaOsvita"
											},
											"functionType": 2,
											"aggregationType": 2,
											"aggregationEvalType": 0
										}
									}
								},
								"dependencies": []
							},
							"formatting": {
								"type": "number",
								"decimalSeparator": ",",
								"decimalPrecision": 0,
								"thousandSeparator": " "
							}
						},
						"text": {
							"template": "#ResourceString(UCDPeriodicaEducationMetric_template)#",
							"metricMacros": "{0}",
							"fontSizeMode": "medium"
						},
						"layout": {
							"color": "dark-turquoise"
						},
						"theme": "full-fill"
					},
					"visible": false
				},
				"parentName": "UCDStatsContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "ExpansionPanel_fch13v4",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ExpansionPanel_fch13v4_title)#",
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
					"visible": true,
					"alignItems": "stretch"
				},
				"parentName": "UCDTab",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridContainer_kgcklyi",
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
				"parentName": "ExpansionPanel_fch13v4",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_6mhs969",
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
				"parentName": "GridContainer_kgcklyi",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_yhn9xtu",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_yhn9xtu_caption)#",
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
							"dataSourceName": "GridDetail_8nd56oeDS"
						}
					}
				},
				"parentName": "FlexContainer_6mhs969",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_66wnk3j",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_66wnk3j_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "FlexContainer_6mhs969",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_qzzm1vs",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_qzzm1vs_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_8nd56oe"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_66wnk3j",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_7it288r",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_7it288r_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "BtcLicenses"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_66wnk3j",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_pc6guhv",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_pc6guhv_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"GridDetail_8nd56oe"
					]
				},
				"parentName": "FlexContainer_6mhs969",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridContainer_zcd5u83",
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
				"parentName": "ExpansionPanel_fch13v4",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ActivatedLicensesList",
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
						},
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					},
					"items": "$GridDetail_8nd56oe",
					"activeRow": "$GridDetail_8nd56oe_ActiveRow",
					"selectionState": "$GridDetail_8nd56oe_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_8nd56oe_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_8nd56oeDS_Id",
					"columns": [
						{
							"id": "cc7d5169-4b63-fef1-ddc7-69b5676979a9",
							"code": "GridDetail_8nd56oeDS_BtcUcdNumber",
							"caption": "#ResourceString(GridDetail_8nd56oeDS_BtcUcdNumber)#",
							"dataValueType": 28
						},
						{
							"id": "0ed10d7d-0d9a-1061-4b2d-a43576c54c00",
							"code": "GridDetail_8nd56oeDS_BtcUcdProductCode",
							"path": "BtcUcdProductCode",
							"caption": "#ResourceString(GridDetail_8nd56oeDS_BtcUcdProductCode)#",
							"dataValueType": 28
						},
						{
							"id": "c9df9b5d-220e-3a40-af25-c8856a22bb2d",
							"code": "GridDetail_8nd56oeDS_BtcUcdProduct",
							"path": "BtcUcdProduct",
							"caption": "#ResourceString(GridDetail_8nd56oeDS_BtcUcdProduct)#",
							"dataValueType": 10,
							"referenceSchemaName": "Product",
							"width": 225
						},
						{
							"id": "279edfa7-8339-b385-0d37-bafe3c7b513e",
							"code": "GridDetail_8nd56oeDS_BtcUcdStartDate",
							"path": "BtcUcdStartDate",
							"caption": "#ResourceString(GridDetail_8nd56oeDS_BtcUcdStartDate)#",
							"dataValueType": 7,
							"width": 241
						}
					],
					"bulkActions": []
				},
				"parentName": "GridContainer_zcd5u83",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_8nd56oe_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_8nd56oe",
							"filters": "$GridDetail_8nd56oe | crt.ToCollectionFilters : 'GridDetail_8nd56oe' : $GridDetail_8nd56oe_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_8nd56oe_SelectionState"
						}
					}
				},
				"parentName": "ActivatedLicensesList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_8nd56oe_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_8nd56oeDS",
							"filters": "$GridDetail_8nd56oe | crt.ToCollectionFilters : 'GridDetail_8nd56oe' : $GridDetail_8nd56oe_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_8nd56oe_SelectionState"
						}
					}
				},
				"parentName": "ActivatedLicensesList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ExpansionPanel_6chczdf",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ExpansionPanel_6chczdf_title)#",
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
					"visible": true,
					"alignItems": "stretch"
				},
				"parentName": "UCDTab",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridContainer_snx96qg",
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
				"parentName": "ExpansionPanel_6chczdf",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_ehm24e6",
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
				"parentName": "GridContainer_snx96qg",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_w19gdco",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_w19gdco_caption)#",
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
							"dataSourceName": "UCDActivatedListDS"
						}
					}
				},
				"parentName": "FlexContainer_ehm24e6",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_qqy5toz",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_qqy5toz_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "FlexContainer_ehm24e6",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_mpt76t4",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_mpt76t4_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "UCDActivatedList"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_qqy5toz",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_miepm8b",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_miepm8b_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "BtcLicenses"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_qqy5toz",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_hlx0gyw",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_hlx0gyw_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"UCDActivatedList"
					]
				},
				"parentName": "FlexContainer_ehm24e6",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridContainer_gpg4fmu",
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
				"parentName": "ExpansionPanel_6chczdf",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UCDActivatedList",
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
						},
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					},
					"items": "$GridDetail_1jq8upw",
					"activeRow": "$GridDetail_1jq8upw_ActiveRow",
					"selectionState": "$GridDetail_1jq8upw_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_1jq8upw_SelectionState"
					},
					"primaryColumnName": "UCDActivatedListDS_Id",
					"columns": [
						{
							"id": "fd6a81e0-786e-1a7f-4af0-3a43b04abf90",
							"code": "UCDActivatedListDS_BtcUcdNumber",
							"caption": "#ResourceString(UCDActivatedListDS_BtcUcdNumber)#",
							"dataValueType": 28
						},
						{
							"id": "9a22e823-2ba9-485f-205c-f723055fccb5",
							"code": "UCDActivatedListDS_BtcUcdProductCode",
							"path": "BtcUcdProductCode",
							"caption": "#ResourceString(UCDActivatedListDS_BtcUcdProductCode)#",
							"dataValueType": 28
						},
						{
							"id": "ba60bf4b-6186-f4d3-1f3f-51c6b911877d",
							"code": "UCDActivatedListDS_BtcUcdProduct",
							"path": "BtcUcdProduct",
							"caption": "#ResourceString(UCDActivatedListDS_BtcUcdProduct)#",
							"dataValueType": 10,
							"referenceSchemaName": "Product",
							"width": 234
						},
						{
							"id": "5d4729c9-c558-03b8-0cba-5676305d80a6",
							"code": "UCDActivatedListDS_BtcUcdStartDate",
							"path": "BtcUcdStartDate",
							"caption": "#ResourceString(UCDActivatedListDS_BtcUcdStartDate)#",
							"dataValueType": 7
						}
					],
					"bulkActions": []
				},
				"parentName": "GridContainer_gpg4fmu",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UCDActivatedList_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "UCDActivatedList",
							"filters": "$GridDetail_1jq8upw | crt.ToCollectionFilters : 'GridDetail_1jq8upw' : $GridDetail_1jq8upw_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_1jq8upw_SelectionState"
						}
					}
				},
				"parentName": "UCDActivatedList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UCDActivatedList_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "UCDActivatedListDS",
							"filters": "$GridDetail_1jq8upw | crt.ToCollectionFilters : 'GridDetail_1jq8upw' : $GridDetail_1jq8upw_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_1jq8upw_SelectionState"
						}
					}
				},
				"parentName": "UCDActivatedList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ExpansionPanel_l2ln99j",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ExpansionPanel_l2ln99j_title)#",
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
					"visible": true,
					"alignItems": "stretch"
				},
				"parentName": "UCDTab",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "GridContainer_fo5ykv6",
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
				"parentName": "ExpansionPanel_l2ln99j",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_sgc557h",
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
				"parentName": "GridContainer_fo5ykv6",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_pynlwh2",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_pynlwh2_caption)#",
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
							"dataSourceName": "GridDetail_zugks0iDS"
						}
					}
				},
				"parentName": "FlexContainer_sgc557h",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_hxd9ccr",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_hxd9ccr_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "FlexContainer_sgc557h",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_2xklr6b",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_2xklr6b_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_zugks0i"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_hxd9ccr",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_blfvrq3",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_blfvrq3_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "BtcLicenses"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_hxd9ccr",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_u7jpmtd",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_u7jpmtd_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"GridDetail_zugks0i"
					]
				},
				"parentName": "FlexContainer_sgc557h",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridContainer_65dyr2l",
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
				"parentName": "ExpansionPanel_l2ln99j",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UCDConsigneeList",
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
						},
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					},
					"items": "$GridDetail_zugks0i",
					"activeRow": "$GridDetail_zugks0i_ActiveRow",
					"selectionState": "$GridDetail_zugks0i_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_zugks0i_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_zugks0iDS_Id",
					"columns": [
						{
							"id": "4ecf6f63-c0f5-3202-5168-78fb7df3ab17",
							"code": "GridDetail_zugks0iDS_BtcUcdNumber",
							"caption": "#ResourceString(GridDetail_zugks0iDS_BtcUcdNumber)#",
							"dataValueType": 28
						},
						{
							"id": "e8c4de4b-37f5-f62c-9e5d-82b2cb57f16a",
							"code": "GridDetail_zugks0iDS_BtcUcdProductCode",
							"path": "BtcUcdProductCode",
							"caption": "#ResourceString(GridDetail_zugks0iDS_BtcUcdProductCode)#",
							"dataValueType": 28
						},
						{
							"id": "684d50e7-da68-97c4-43c1-ec5b4ae2a8a0",
							"code": "GridDetail_zugks0iDS_BtcUcdProduct",
							"path": "BtcUcdProduct",
							"caption": "#ResourceString(GridDetail_zugks0iDS_BtcUcdProduct)#",
							"dataValueType": 10,
							"referenceSchemaName": "Product",
							"width": 268
						},
						{
							"id": "aa61dff1-c9b5-0a5e-988f-69a9bbca36ae",
							"code": "GridDetail_zugks0iDS_BtcUcdStartDate",
							"path": "BtcUcdStartDate",
							"caption": "#ResourceString(GridDetail_zugks0iDS_BtcUcdStartDate)#",
							"dataValueType": 7
						}
					],
					"bulkActions": []
				},
				"parentName": "GridContainer_65dyr2l",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_zugks0i_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_zugks0i",
							"filters": "$GridDetail_zugks0i | crt.ToCollectionFilters : 'GridDetail_zugks0i' : $GridDetail_zugks0i_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_zugks0i_SelectionState"
						}
					}
				},
				"parentName": "UCDConsigneeList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_zugks0i_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_zugks0iDS",
							"filters": "$GridDetail_zugks0i | crt.ToCollectionFilters : 'GridDetail_zugks0i' : $GridDetail_zugks0i_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_zugks0i_SelectionState"
						}
					}
				},
				"parentName": "UCDConsigneeList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "OrdersTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(OrdersTab_caption)#",
					"iconPosition": "only-text"
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "OrdersExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ExpansionPanel_r6pe6dl_title)#",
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
				"parentName": "OrdersTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_kzj2hmu",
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
				"parentName": "OrdersExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_r3tmgo6",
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
				"parentName": "GridContainer_kzj2hmu",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailAddBtn_ux2t2yl",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailAddBtn_ux2t2yl_caption)#",
					"icon": "add-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.CreateRecordRequest",
						"params": {
							"entityName": "Order"
						}
					}
				},
				"parentName": "FlexContainer_r3tmgo6",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_r0yydbu",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_r0yydbu_caption)#",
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
							"dataSourceName": "GridDetail_hd9ws49DS"
						}
					}
				},
				"parentName": "FlexContainer_r3tmgo6",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_iqxu2i8",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_iqxu2i8_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "FlexContainer_r3tmgo6",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_je6tji1",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_je6tji1_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_hd9ws49"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_iqxu2i8",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_t214lg3",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_t214lg3_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "Order"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_iqxu2i8",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_j914mhr",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_j914mhr_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"GridDetail_hd9ws49"
					]
				},
				"parentName": "FlexContainer_r3tmgo6",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "GridContainer_z6231kh",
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
				"parentName": "OrdersExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "OrdersList",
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
						},
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					},
					"items": "$GridDetail_hd9ws49",
					"activeRow": "$GridDetail_hd9ws49_ActiveRow",
					"selectionState": "$GridDetail_hd9ws49_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_hd9ws49_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_hd9ws49DS_Id",
					"columns": [
						{
							"id": "8cfa8804-3fe2-a336-d73a-1bc09dbd75a9",
							"code": "GridDetail_hd9ws49DS_Number",
							"caption": "#ResourceString(GridDetail_hd9ws49DS_Number)#",
							"dataValueType": 28
						},
						{
							"id": "58f528b1-26c5-450b-7aa6-4a5354ec17ee",
							"code": "GridDetail_hd9ws49DS_Date",
							"path": "Date",
							"caption": "#ResourceString(GridDetail_hd9ws49DS_Date)#",
							"dataValueType": 7
						},
						{
							"id": "ed3ce626-3406-2819-90eb-dc3ea07f3c96",
							"code": "GridDetail_hd9ws49DS_PrimaryPaymentAmount",
							"path": "PrimaryPaymentAmount",
							"caption": "#ResourceString(GridDetail_hd9ws49DS_PrimaryPaymentAmount)#",
							"dataValueType": 6,
							"width": 142.99999237060547
						},
						{
							"id": "eb4132e4-0d25-2eb2-e68e-a94fcde6ab29",
							"code": "GridDetail_hd9ws49DS_Owner",
							"path": "Owner",
							"caption": "#ResourceString(GridDetail_hd9ws49DS_Owner)#",
							"dataValueType": 10,
							"referenceSchemaName": "Contact"
						},
						{
							"id": "06482738-1ce0-1028-16bf-af7706fa02b3",
							"code": "GridDetail_hd9ws49DS_Status",
							"path": "Status",
							"caption": "#ResourceString(GridDetail_hd9ws49DS_Status)#",
							"dataValueType": 10,
							"referenceSchemaName": "OrderStatus"
						}
					],
					"bulkActions": []
				},
				"parentName": "GridContainer_z6231kh",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_hd9ws49_AddTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Додати тег",
					"icon": "tag-icon",
					"clicked": {
						"request": "crt.AddTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_hd9ws49DS",
							"filters": "$GridDetail_hd9ws49 | crt.ToCollectionFilters : 'GridDetail_hd9ws49' : $GridDetail_hd9ws49_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_hd9ws49_SelectionState"
						}
					},
					"items": []
				},
				"parentName": "OrdersList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_hd9ws49_RemoveTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити тег",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.RemoveTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_hd9ws49DS",
							"filters": "$GridDetail_hd9ws49 | crt.ToCollectionFilters : 'GridDetail_hd9ws49' : $GridDetail_hd9ws49_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_hd9ws49_SelectionState"
						}
					}
				},
				"parentName": "GridDetail_hd9ws49_AddTagsBulkAction",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_hd9ws49_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_hd9ws49",
							"filters": "$GridDetail_hd9ws49 | crt.ToCollectionFilters : 'GridDetail_hd9ws49' : $GridDetail_hd9ws49_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_hd9ws49_SelectionState"
						}
					}
				},
				"parentName": "OrdersList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetail_hd9ws49_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_hd9ws49DS",
							"filters": "$GridDetail_hd9ws49 | crt.ToCollectionFilters : 'GridDetail_hd9ws49' : $GridDetail_hd9ws49_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_hd9ws49_SelectionState"
						}
					}
				},
				"parentName": "OrdersList",
				"propertyName": "bulkActions",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "ExpansionPanel_6vhf1gj",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ExpansionPanel_6vhf1gj_title)#",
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
				"parentName": "OrdersTab",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridContainer_ljepjuv",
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
				"parentName": "ExpansionPanel_6vhf1gj",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_z9tei72",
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
				"parentName": "GridContainer_ljepjuv",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailAddBtn_a9dhiqn",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailAddBtn_a9dhiqn_caption)#",
					"icon": "add-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.CreateRecordRequest",
						"params": {
							"entityName": "OrderProduct"
						}
					}
				},
				"parentName": "FlexContainer_z9tei72",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_1o9ta30",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_1o9ta30_caption)#",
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
							"dataSourceName": "GridDetail_yks56q4DS"
						}
					}
				},
				"parentName": "FlexContainer_z9tei72",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_bbmu922",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_bbmu922_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "FlexContainer_z9tei72",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_qo3cz0z",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_qo3cz0z_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_yks56q4"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_bbmu922",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_oq8xhe2",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_oq8xhe2_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "OrderProduct"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_bbmu922",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_xm4n1m4",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_xm4n1m4_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"GridDetail_yks56q4"
					]
				},
				"parentName": "FlexContainer_z9tei72",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "GridContainer_kwjmukq",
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
				"parentName": "ExpansionPanel_6vhf1gj",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "OrderProductsList",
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
						},
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					},
					"items": "$GridDetail_yks56q4",
					"activeRow": "$GridDetail_yks56q4_ActiveRow",
					"selectionState": "$GridDetail_yks56q4_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_yks56q4_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_yks56q4DS_Id",
					"columns": [
						{
							"id": "6cf5f294-f841-c8c5-5454-c648892e3d83",
							"code": "GridDetail_yks56q4DS_Name",
							"caption": "#ResourceString(GridDetail_yks56q4DS_Name)#",
							"dataValueType": 28
						},
						{
							"id": "a951447c-8b7b-817e-9a3d-2e653e3824b4",
							"code": "GridDetail_yks56q4DS_Notes",
							"path": "Notes",
							"caption": "#ResourceString(GridDetail_yks56q4DS_Notes)#",
							"dataValueType": 29
						},
						{
							"id": "82b673ce-b669-4c0f-eb85-eddd19388ceb",
							"code": "GridDetail_yks56q4DS_Product",
							"path": "Product",
							"caption": "#ResourceString(GridDetail_yks56q4DS_Product)#",
							"dataValueType": 10,
							"referenceSchemaName": "Product",
							"width": 276
						},
						{
							"id": "e1bc6eea-7fa8-5844-4470-34099f9062f6",
							"code": "GridDetail_yks56q4DS_CustomProduct",
							"path": "CustomProduct",
							"caption": "#ResourceString(GridDetail_yks56q4DS_CustomProduct)#",
							"dataValueType": 28
						}
					],
					"bulkActions": []
				},
				"parentName": "GridContainer_kwjmukq",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_yks56q4_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_yks56q4DS",
							"filters": "$GridDetail_yks56q4 | crt.ToCollectionFilters : 'GridDetail_yks56q4' : $GridDetail_yks56q4_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_yks56q4_SelectionState"
						}
					}
				},
				"parentName": "OrderProductsList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ContractsTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(ContractsTab_caption)#",
					"iconPosition": "only-text"
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "ContractsExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ContractsExpansionPanel_title)#",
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
					"fitContent": true
				},
				"parentName": "ContractsTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_brbiw6o",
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
				"parentName": "ContractsExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_1akzo32",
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
				"parentName": "GridContainer_brbiw6o",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailAddBtn_9ew9jyz",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailAddBtn_9ew9jyz_caption)#",
					"icon": "add-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.CreateRecordRequest",
						"params": {
							"entityName": "Contract"
						}
					}
				},
				"parentName": "FlexContainer_1akzo32",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_2579ykj",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_2579ykj_caption)#",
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
							"dataSourceName": "GridDetail_oacynxoDS"
						}
					}
				},
				"parentName": "FlexContainer_1akzo32",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_hankpeh",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_hankpeh_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "FlexContainer_1akzo32",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_ihmcrzc",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_ihmcrzc_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_oacynxo"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_hankpeh",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_evi09fk",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_evi09fk_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "Contract"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_hankpeh",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_wp9xrc9",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_wp9xrc9_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"GridDetail_oacynxo"
					]
				},
				"parentName": "FlexContainer_1akzo32",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "GridContainer_4txh6za",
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
				"parentName": "ContractsExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ContractsList",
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
						},
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					},
					"items": "$GridDetail_oacynxo",
					"activeRow": "$GridDetail_oacynxo_ActiveRow",
					"selectionState": "$GridDetail_oacynxo_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_oacynxo_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_oacynxoDS_Id",
					"columns": [
						{
							"id": "99ea6f9f-d012-4bc1-ed2a-9e06fb9e19fb",
							"code": "GridDetail_oacynxoDS_Number",
							"caption": "#ResourceString(GridDetail_oacynxoDS_Number)#",
							"dataValueType": 28
						},
						{
							"id": "92537446-1c73-2060-488d-3a9ab025c827",
							"code": "GridDetail_oacynxoDS_Type",
							"path": "Type",
							"caption": "#ResourceString(GridDetail_oacynxoDS_Type)#",
							"dataValueType": 10,
							"referenceSchemaName": "ContractType"
						},
						{
							"id": "62aba870-ab08-f769-460e-8d385e6f5dd7",
							"code": "GridDetail_oacynxoDS_StartDate",
							"path": "StartDate",
							"caption": "#ResourceString(GridDetail_oacynxoDS_StartDate)#",
							"dataValueType": 8,
							"width": 211
						},
						{
							"id": "8d8c983b-5c73-4dca-0689-0e0ef0685337",
							"code": "GridDetail_oacynxoDS_State",
							"path": "State",
							"caption": "#ResourceString(GridDetail_oacynxoDS_State)#",
							"dataValueType": 10,
							"referenceSchemaName": "ContractState",
							"width": 258
						}
					],
					"bulkActions": []
				},
				"parentName": "GridContainer_4txh6za",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_oacynxo_AddTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Додати тег",
					"icon": "tag-icon",
					"clicked": {
						"request": "crt.AddTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_oacynxoDS",
							"filters": "$GridDetail_oacynxo | crt.ToCollectionFilters : 'GridDetail_oacynxo' : $GridDetail_oacynxo_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_oacynxo_SelectionState"
						}
					},
					"items": []
				},
				"parentName": "ContractsList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_oacynxo_RemoveTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити тег",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.RemoveTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_oacynxoDS",
							"filters": "$GridDetail_oacynxo | crt.ToCollectionFilters : 'GridDetail_oacynxo' : $GridDetail_oacynxo_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_oacynxo_SelectionState"
						}
					}
				},
				"parentName": "GridDetail_oacynxo_AddTagsBulkAction",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_oacynxo_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_oacynxo",
							"filters": "$GridDetail_oacynxo | crt.ToCollectionFilters : 'GridDetail_oacynxo' : $GridDetail_oacynxo_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_oacynxo_SelectionState"
						}
					}
				},
				"parentName": "ContractsList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetail_oacynxo_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_oacynxoDS",
							"filters": "$GridDetail_oacynxo | crt.ToCollectionFilters : 'GridDetail_oacynxo' : $GridDetail_oacynxo_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_oacynxo_SelectionState"
						}
					}
				},
				"parentName": "ContractsList",
				"propertyName": "bulkActions",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Order_682m6lj",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Contact",
					"sortedByColumn": "CreatedOn",
					"ownerColumn": "CreatedBy",
					"iconId": null,
					"data": {
						"uId": "80294582-06b5-4faa-a85f-3323e5536b71",
						"schemaName": "Order",
						"schemaType": null,
						"filter": null,
						"columns": [
							{
								"columnName": "CreatedOn",
								"columnLayout": null
							},
							{
								"columnName": "Number",
								"columnLayout": null
							},
							{
								"columnName": "Account",
								"columnLayout": {
									"column": 1,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Contact",
								"columnLayout": {
									"column": 4,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Status",
								"columnLayout": {
									"column": 1,
									"row": 2,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Amount",
								"columnLayout": {
									"column": 4,
									"row": 2,
									"colSpan": 3,
									"rowSpan": 1
								}
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Document_i9y2hze",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Contact",
					"sortedByColumn": "CreatedOn",
					"ownerColumn": "CreatedBy",
					"iconId": null,
					"data": {
						"uId": "8b33b6b2-19f7-4222-9161-b4054b3fbb09",
						"schemaName": "Document",
						"schemaType": null,
						"filter": null,
						"columns": [
							{
								"columnName": "CreatedOn",
								"columnLayout": null
							},
							{
								"columnName": "Number",
								"columnLayout": null
							},
							{
								"columnName": "Type",
								"columnLayout": {
									"column": 1,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "State",
								"columnLayout": {
									"column": 4,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Call_mp5li6b",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Contact",
					"sortedByColumn": "CreatedOn",
					"ownerColumn": "Contact",
					"iconId": null,
					"data": {
						"uId": "2f81fa05-11ae-400d-8e07-5ef6a620d1ad",
						"schemaName": "Call",
						"schemaType": null,
						"filter": null,
						"columns": [
							{
								"columnName": "StartDate",
								"columnLayout": {
									"column": 1,
									"row": 1,
									"colSpan": 4,
									"rowSpan": 1
								}
							},
							{
								"columnName": "EndDate",
								"columnLayout": {
									"column": 5,
									"row": 1,
									"colSpan": 4,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Duration",
								"columnLayout": {
									"column": 9,
									"row": 1,
									"colSpan": 4,
									"rowSpan": 1
								}
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Order_vnhary6",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Contact",
					"sortedByColumn": "CreatedOn",
					"ownerColumn": "CreatedBy",
					"iconId": null,
					"data": {
						"uId": "80294582-06b5-4faa-a85f-3323e5536b71",
						"schemaName": "Order",
						"schemaType": null,
						"filter": null,
						"columns": [
							{
								"columnName": "CreatedOn",
								"columnLayout": null
							},
							{
								"columnName": "Number",
								"columnLayout": null
							},
							{
								"columnName": "Account",
								"columnLayout": {
									"column": 1,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Contact",
								"columnLayout": {
									"column": 4,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Status",
								"columnLayout": {
									"column": 1,
									"row": 2,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Amount",
								"columnLayout": {
									"column": 4,
									"row": 2,
									"colSpan": 3,
									"rowSpan": 1
								}
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Contract_d7r0zhv",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "BtcConsignee",
					"sortedByColumn": "CreatedOn",
					"ownerColumn": "CreatedBy",
					"iconId": null,
					"data": {
						"uId": "897be3e4-0333-467d-88e2-b7a945c0d810",
						"schemaName": "Contract",
						"schemaType": null,
						"filter": null,
						"columns": [
							{
								"columnName": "CreatedOn",
								"columnLayout": null
							},
							{
								"columnName": "Number",
								"columnLayout": null
							},
							{
								"columnName": "Account",
								"columnLayout": {
									"column": 1,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Contact",
								"columnLayout": {
									"column": 4,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "State",
								"columnLayout": {
									"column": 7,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "StartDate",
								"columnLayout": {
									"column": 1,
									"row": 2,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "EndDate",
								"columnLayout": {
									"column": 2,
									"row": 2,
									"colSpan": 3,
									"rowSpan": 1
								}
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Call_z0z695r",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Contact",
					"sortedByColumn": "CreatedOn",
					"ownerColumn": "Contact",
					"iconId": null,
					"data": {
						"uId": "2f81fa05-11ae-400d-8e07-5ef6a620d1ad",
						"schemaName": "Call",
						"schemaType": null,
						"filter": null,
						"columns": [
							{
								"columnName": "StartDate",
								"columnLayout": {
									"column": 1,
									"row": 1,
									"colSpan": 4,
									"rowSpan": 1
								}
							},
							{
								"columnName": "EndDate",
								"columnLayout": {
									"column": 5,
									"row": 1,
									"colSpan": 4,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Duration",
								"columnLayout": {
									"column": 9,
									"row": 1,
									"colSpan": 4,
									"rowSpan": 1
								}
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Lead_07rezy3",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "CreatedBy",
					"sortedByColumn": "CreatedOn",
					"ownerColumn": "CreatedBy",
					"iconId": null,
					"data": {
						"uId": "41af89e9-750b-4ebb-8cac-ff39b64841ec",
						"schemaName": "Lead",
						"schemaType": null,
						"filter": null,
						"columns": [
							{
								"columnName": "CreatedOn",
								"columnLayout": null
							},
							{
								"columnName": "LeadName",
								"columnLayout": null
							},
							{
								"columnName": "QualifiedAccount",
								"columnLayout": {
									"column": 1,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "QualifiedContact",
								"columnLayout": {
									"column": 4,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "QualifyStatus",
								"columnLayout": {
									"column": 1,
									"row": 2,
									"colSpan": 3,
									"rowSpan": 1
								}
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Contract_qgbf3o8",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "BtcConsignee",
					"sortedByColumn": "CreatedOn",
					"ownerColumn": "CreatedBy",
					"iconId": null,
					"data": {
						"uId": "897be3e4-0333-467d-88e2-b7a945c0d810",
						"schemaName": "Contract",
						"schemaType": null,
						"filter": null,
						"columns": [
							{
								"columnName": "CreatedOn",
								"columnLayout": null
							},
							{
								"columnName": "Number",
								"columnLayout": null
							},
							{
								"columnName": "Account",
								"columnLayout": {
									"column": 1,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Contact",
								"columnLayout": {
									"column": 4,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "State",
								"columnLayout": {
									"column": 7,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "StartDate",
								"columnLayout": {
									"column": 1,
									"row": 2,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "EndDate",
								"columnLayout": {
									"column": 2,
									"row": 2,
									"colSpan": 3,
									"rowSpan": 1
								}
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Case_t9htjxt",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Contact",
					"sortedByColumn": "RegisteredOn",
					"ownerColumn": "Owner",
					"iconId": null,
					"data": {
						"uId": "117d32f9-8275-4534-8411-1c66115ce9cd",
						"schemaName": "Case",
						"schemaType": null,
						"filter": null,
						"columns": [
							{
								"columnName": "Category",
								"columnLayout": {
									"column": 1,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Priority",
								"columnLayout": {
									"column": 4,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Status",
								"columnLayout": {
									"column": 7,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "SolutionDate",
								"columnLayout": {
									"column": 10,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Symptoms",
								"columnLayout": {
									"column": 1,
									"row": 2,
									"colSpan": 12,
									"rowSpan": 1
								}
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "insert",
				"name": "TimelineTile_OmniChat_3nvcllg",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Contact",
					"sortedByColumn": "CreatedOn",
					"ownerColumn": "Contact",
					"iconId": null,
					"data": {
						"uId": "af1f685c-315b-4b44-a957-c5094417a57a",
						"schemaName": "OmniChat",
						"schemaType": null,
						"filter": null,
						"columns": [
							{
								"columnName": "CreatedOn",
								"columnLayout": null
							},
							{
								"columnName": "Name",
								"columnLayout": null
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 9
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Document_7jm70x3",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Contact",
					"sortedByColumn": "CreatedOn",
					"ownerColumn": "CreatedBy",
					"iconId": null,
					"data": {
						"uId": "8b33b6b2-19f7-4222-9161-b4054b3fbb09",
						"schemaName": "Document",
						"schemaType": null,
						"filter": null,
						"columns": [
							{
								"columnName": "CreatedOn",
								"columnLayout": null
							},
							{
								"columnName": "Number",
								"columnLayout": null
							},
							{
								"columnName": "Type",
								"columnLayout": {
									"column": 1,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "State",
								"columnLayout": {
									"column": 4,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 10
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Lead_d831d58",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "CreatedBy",
					"sortedByColumn": "CreatedOn",
					"ownerColumn": "CreatedBy",
					"iconId": null,
					"data": {
						"uId": "41af89e9-750b-4ebb-8cac-ff39b64841ec",
						"schemaName": "Lead",
						"schemaType": null,
						"filter": null,
						"columns": [
							{
								"columnName": "CreatedOn",
								"columnLayout": null
							},
							{
								"columnName": "LeadName",
								"columnLayout": null
							},
							{
								"columnName": "QualifiedAccount",
								"columnLayout": {
									"column": 1,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "QualifiedContact",
								"columnLayout": {
									"column": 4,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "QualifyStatus",
								"columnLayout": {
									"column": 1,
									"row": 2,
									"colSpan": 3,
									"rowSpan": 1
								}
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 11
			},
			{
				"operation": "insert",
				"name": "TimelineTile_OmniChat_dmnjvw9",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Contact",
					"sortedByColumn": "CreatedOn",
					"ownerColumn": "Contact",
					"iconId": null,
					"data": {
						"uId": "af1f685c-315b-4b44-a957-c5094417a57a",
						"schemaName": "OmniChat",
						"schemaType": null,
						"filter": null,
						"columns": [
							{
								"columnName": "CreatedOn",
								"columnLayout": null
							},
							{
								"columnName": "Name",
								"columnLayout": null
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 12
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Case_4aq6yto",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Contact",
					"sortedByColumn": "RegisteredOn",
					"ownerColumn": "Owner",
					"iconId": null,
					"data": {
						"uId": "117d32f9-8275-4534-8411-1c66115ce9cd",
						"schemaName": "Case",
						"schemaType": null,
						"filter": null,
						"columns": [
							{
								"columnName": "Category",
								"columnLayout": {
									"column": 1,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Priority",
								"columnLayout": {
									"column": 4,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Status",
								"columnLayout": {
									"column": 7,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "SolutionDate",
								"columnLayout": {
									"column": 10,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Symptoms",
								"columnLayout": {
									"column": 1,
									"row": 2,
									"colSpan": 12,
									"rowSpan": 1
								}
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 13
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Email_z5qhyka",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Author",
					"sortedByColumn": "SendDate",
					"ownerColumn": "SenderContact",
					"iconId": null,
					"data": {
						"uId": "c449d832-a4cc-4b01-b9d5-8a12c42a9f89",
						"schemaName": "Activity",
						"schemaType": "Email",
						"filter": {
							"columnName": "Type",
							"columnValue": "e2831dec-cfc0-df11-b00f-001d60e938c6",
							"comparisonType": 3
						},
						"columns": [
							{
								"columnName": "Title",
								"columnLayout": {
									"column": 1,
									"row": 1,
									"colSpan": 12,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Body",
								"columnLayout": {
									"column": 1,
									"row": 2,
									"colSpan": 12,
									"rowSpan": 2
								}
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 14
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Email_g9690kx",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Author",
					"sortedByColumn": "SendDate",
					"ownerColumn": "SenderContact",
					"iconId": null,
					"data": {
						"uId": "c449d832-a4cc-4b01-b9d5-8a12c42a9f89",
						"schemaName": "Activity",
						"schemaType": "Email",
						"filter": {
							"columnName": "Type",
							"columnValue": "e2831dec-cfc0-df11-b00f-001d60e938c6",
							"comparisonType": 3
						},
						"columns": [
							{
								"columnName": "Title",
								"columnLayout": {
									"column": 1,
									"row": 1,
									"colSpan": 12,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Body",
								"columnLayout": {
									"column": 1,
									"row": 2,
									"colSpan": 12,
									"rowSpan": 2
								}
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 15
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Activity_fj7kmg6",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Author",
					"sortedByColumn": "CreatedOn",
					"ownerColumn": "Owner",
					"iconId": null,
					"data": {
						"uId": "c449d832-a4cc-4b01-b9d5-8a12c42a9f89",
						"schemaName": "Activity",
						"schemaType": "Activity",
						"filter": {
							"columnName": "Type",
							"columnValue": "e2831dec-cfc0-df11-b00f-001d60e938c6",
							"comparisonType": 4
						},
						"columns": [
							{
								"columnName": "Title",
								"columnLayout": null
							},
							{
								"columnName": "Status",
								"columnLayout": {
									"column": 1,
									"row": 1,
									"colSpan": 6,
									"rowSpan": 1
								}
							},
							{
								"columnName": "DetailedResult",
								"columnLayout": {
									"column": 1,
									"row": 2,
									"colSpan": 6,
									"rowSpan": 1
								}
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 16
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Activity_k05n2nr",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Author",
					"sortedByColumn": "CreatedOn",
					"ownerColumn": "Owner",
					"iconId": null,
					"data": {
						"uId": "c449d832-a4cc-4b01-b9d5-8a12c42a9f89",
						"schemaName": "Activity",
						"schemaType": "Activity",
						"filter": {
							"columnName": "Type",
							"columnValue": "e2831dec-cfc0-df11-b00f-001d60e938c6",
							"comparisonType": 4
						},
						"columns": [
							{
								"columnName": "Title",
								"columnLayout": null
							},
							{
								"columnName": "Status",
								"columnLayout": {
									"column": 1,
									"row": 1,
									"colSpan": 6,
									"rowSpan": 1
								}
							},
							{
								"columnName": "DetailedResult",
								"columnLayout": {
									"column": 1,
									"row": 2,
									"colSpan": 6,
									"rowSpan": 1
								}
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 17
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Invoice_0ot399e",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Contact",
					"sortedByColumn": "CreatedOn",
					"ownerColumn": "CreatedBy",
					"iconId": null,
					"data": {
						"uId": "bfb313dd-bb55-4e1b-8e42-3d346e0da7c5",
						"schemaName": "Invoice",
						"schemaType": null,
						"filter": null,
						"columns": [
							{
								"columnName": "CreatedOn",
								"columnLayout": null
							},
							{
								"columnName": "Number",
								"columnLayout": null
							},
							{
								"columnName": "Account",
								"columnLayout": {
									"column": 1,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Contact",
								"columnLayout": {
									"column": 4,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "PaymentStatus",
								"columnLayout": {
									"column": 7,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Amount",
								"columnLayout": {
									"column": 1,
									"row": 2,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "DueDate",
								"columnLayout": {
									"column": 4,
									"row": 2,
									"colSpan": 3,
									"rowSpan": 1
								}
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 18
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Invoice_t3b2gpn",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Contact",
					"sortedByColumn": "CreatedOn",
					"ownerColumn": "CreatedBy",
					"iconId": null,
					"data": {
						"uId": "bfb313dd-bb55-4e1b-8e42-3d346e0da7c5",
						"schemaName": "Invoice",
						"schemaType": null,
						"filter": null,
						"columns": [
							{
								"columnName": "CreatedOn",
								"columnLayout": null
							},
							{
								"columnName": "Number",
								"columnLayout": null
							},
							{
								"columnName": "Account",
								"columnLayout": {
									"column": 1,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Contact",
								"columnLayout": {
									"column": 4,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "PaymentStatus",
								"columnLayout": {
									"column": 7,
									"row": 1,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "Amount",
								"columnLayout": {
									"column": 1,
									"row": 2,
									"colSpan": 3,
									"rowSpan": 1
								}
							},
							{
								"columnName": "DueDate",
								"columnLayout": {
									"column": 4,
									"row": 2,
									"colSpan": 3,
									"rowSpan": 1
								}
							}
						],
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 19
			},
			{
				"operation": "insert",
				"name": "TimelineTile_SysFile_ta9kwyy",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"sortedByColumn": "CreatedOn",
					"data": {
						"schemaType": "SysFile",
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 20
			},
			{
				"operation": "insert",
				"name": "TimelineTile_SysFile_rhgnytx",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"data": {
						"schemaType": "SysFile",
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 21
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Feed_pl8dkvz",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"sortedByColumn": "CreatedOn",
					"data": {
						"schemaType": "Feed",
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 22
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Feed_yw3xby5",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"data": {
						"schemaType": "Feed",
						"isDefault": true
					}
				},
				"parentName": "Timeline",
				"propertyName": "items",
				"index": 23
			},
			{
				"operation": "insert",
				"name": "DirectionsExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(DirectionsExpansionPanel_title)#",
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
					"fitContent": true
				},
				"parentName": "MarketingTabGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_wxrnrrb",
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
				"parentName": "DirectionsExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_pz09nwt",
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
				"parentName": "GridContainer_wxrnrrb",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_pmv71gm",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_pmv71gm_caption)#",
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
							"dataSourceName": "GridDetail_isldszfDS"
						}
					}
				},
				"parentName": "FlexContainer_pz09nwt",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_t064xnb",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_t064xnb_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "FlexContainer_pz09nwt",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_8hthn41",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_8hthn41_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_isldszf"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_t064xnb",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_v30xic1",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_v30xic1_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "EdlDirectionInContact"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_t064xnb",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridContainer_hrl7d7w",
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
				"parentName": "DirectionsExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "DirectionsList",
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
					"items": "$GridDetail_isldszf",
					"activeRow": "$GridDetail_isldszf_ActiveRow",
					"selectionState": "$GridDetail_isldszf_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_isldszf_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_isldszfDS_Id",
					"columns": [
						{
							"id": "b9c5d031-0e27-b6f3-e490-44f83620756b",
							"code": "GridDetail_isldszfDS_Direction",
							"path": "Direction",
							"caption": "#ResourceString(GridDetail_isldszfDS_Direction)#",
							"dataValueType": 10,
							"referenceSchemaName": "BtcGoods",
							"width": 221
						},
						{
							"id": "d5197696-2ba2-7ab8-58b1-ccdea7d013d8",
							"code": "GridDetail_isldszfDS_HasAccessToDirectionBase",
							"path": "HasAccessToDirectionBase",
							"caption": "#ResourceString(GridDetail_isldszfDS_HasAccessToDirectionBase)#",
							"dataValueType": 12,
							"width": 217.99999237060547
						},
						{
							"id": "32a13e44-5963-f8ec-e823-467e7aa714ec",
							"code": "GridDetail_isldszfDS_IsSubscribedToEmailNewsletter",
							"path": "IsSubscribedToEmailNewsletter",
							"caption": "#ResourceString(GridDetail_isldszfDS_IsSubscribedToEmailNewsletter)#",
							"dataValueType": 12,
							"width": 265.9985656738281
						},
						{
							"id": "22b7a640-1f3b-0c6d-074a-da15176e841d",
							"code": "GridDetail_isldszfDS_SubscriptionStatusSource",
							"path": "SubscriptionStatusSource",
							"caption": "#ResourceString(GridDetail_isldszfDS_SubscriptionStatusSource)#",
							"dataValueType": 10,
							"referenceSchemaName": "EdlSubscriptionStatusSource",
							"width": 255
						}
					],
					"bulkActions": []
				},
				"parentName": "GridContainer_hrl7d7w",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_isldszf_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_isldszfDS",
							"filters": "$GridDetail_isldszf | crt.ToCollectionFilters : 'GridDetail_isldszf' : $GridDetail_isldszf_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_isldszf_SelectionState"
						}
					}
				},
				"parentName": "DirectionsList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "HistoryTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(HistoryTab_caption)#",
					"iconPosition": "only-text"
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "insert",
				"name": "CallsExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(CallsExpansionPanel_title)#",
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
					"fitContent": true
				},
				"parentName": "HistoryTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_071gxxe",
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
				"name": "FlexContainer_qmjor9c",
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
				"parentName": "GridContainer_071gxxe",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_obsdphn",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_obsdphn_caption)#",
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
							"dataSourceName": "GridDetail_m0erm44DS"
						}
					}
				},
				"parentName": "FlexContainer_qmjor9c",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_mllztx1",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_mllztx1_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"GridDetail_m0erm44"
					]
				},
				"parentName": "FlexContainer_qmjor9c",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridContainer_3rj614e",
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
					"items": "$GridDetail_m0erm44",
					"activeRow": "$GridDetail_m0erm44_ActiveRow",
					"selectionState": "$GridDetail_m0erm44_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_m0erm44_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_m0erm44DS_Id",
					"columns": [
						{
							"id": "16966833-742f-9e5e-b872-3bcf30ad1e26",
							"code": "GridDetail_m0erm44DS_CreatedBy",
							"path": "CreatedBy",
							"caption": "#ResourceString(GridDetail_m0erm44DS_CreatedBy)#",
							"dataValueType": 10,
							"referenceSchemaName": "Contact"
						},
						{
							"id": "e98c79d0-2af6-101e-439b-f7ada20cd802",
							"code": "GridDetail_m0erm44DS_CreatedOn",
							"path": "CreatedOn",
							"caption": "#ResourceString(GridDetail_m0erm44DS_CreatedOn)#",
							"dataValueType": 7
						},
						{
							"id": "f23a37d4-6225-65e4-5cd7-ab902cc31bbe",
							"code": "GridDetail_m0erm44DS_Direction",
							"path": "Direction",
							"caption": "#ResourceString(GridDetail_m0erm44DS_Direction)#",
							"dataValueType": 10,
							"referenceSchemaName": "CallDirection",
							"width": 159
						},
						{
							"id": "730e12ff-5c3a-50a4-7b46-512844480c7a",
							"code": "GridDetail_m0erm44DS_CallerId",
							"path": "CallerId",
							"caption": "#ResourceString(GridDetail_m0erm44DS_CallerId)#",
							"dataValueType": 28,
							"width": 212.99998474121094
						},
						{
							"id": "a7a4cc0d-706a-4caa-cefb-f9726b2ae5a0",
							"code": "GridDetail_m0erm44DS_CalledId",
							"path": "CalledId",
							"caption": "#ResourceString(GridDetail_m0erm44DS_CalledId)#",
							"dataValueType": 28,
							"width": 205.99998474121094
						},
						{
							"id": "27d5e4d3-90d6-f1af-c1d4-4b720835e066",
							"code": "GridDetail_m0erm44DS_Duration",
							"path": "Duration",
							"caption": "#ResourceString(GridDetail_m0erm44DS_Duration)#",
							"dataValueType": 4,
							"width": 114
						},
						{
							"id": "b427fb64-5e09-822c-3966-bacb166e0271",
							"code": "GridDetail_m0erm44DS_Account",
							"path": "Account",
							"caption": "#ResourceString(GridDetail_m0erm44DS_Account)#",
							"dataValueType": 10,
							"referenceSchemaName": "Account"
						}
					],
					"bulkActions": []
				},
				"parentName": "GridContainer_3rj614e",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_m0erm44_AddTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Додати тег",
					"icon": "tag-icon",
					"clicked": {
						"request": "crt.AddTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_m0erm44DS",
							"filters": "$GridDetail_m0erm44 | crt.ToCollectionFilters : 'GridDetail_m0erm44' : $GridDetail_m0erm44_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_m0erm44_SelectionState"
						}
					},
					"items": []
				},
				"parentName": "CallsList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_m0erm44_RemoveTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити тег",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.RemoveTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_m0erm44DS",
							"filters": "$GridDetail_m0erm44 | crt.ToCollectionFilters : 'GridDetail_m0erm44' : $GridDetail_m0erm44_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_m0erm44_SelectionState"
						}
					}
				},
				"parentName": "GridDetail_m0erm44_AddTagsBulkAction",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_m0erm44_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_m0erm44",
							"filters": "$GridDetail_m0erm44 | crt.ToCollectionFilters : 'GridDetail_m0erm44' : $GridDetail_m0erm44_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_m0erm44_SelectionState"
						}
					}
				},
				"parentName": "CallsList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetail_m0erm44_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_m0erm44DS",
							"filters": "$GridDetail_m0erm44 | crt.ToCollectionFilters : 'GridDetail_m0erm44' : $GridDetail_m0erm44_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_m0erm44_SelectionState"
						}
					}
				},
				"parentName": "CallsList",
				"propertyName": "bulkActions",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "ActivitiesExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ExpansionPanel_wg6kfzz_title)#",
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
					"fitContent": true
				},
				"parentName": "HistoryTab",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridContainer_5jwcbw6",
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
				"parentName": "ActivitiesExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_x6rxoug",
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
				"parentName": "GridContainer_5jwcbw6",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_x8ekc7s",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_x8ekc7s_caption)#",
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
							"dataSourceName": "GridDetail_8i5zodfDS"
						}
					}
				},
				"parentName": "FlexContainer_x6rxoug",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_3iqpoem",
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
				"parentName": "ActivitiesExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ActivitiesList",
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
						},
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					},
					"items": "$GridDetail_8i5zodf",
					"activeRow": "$GridDetail_8i5zodf_ActiveRow",
					"selectionState": "$GridDetail_8i5zodf_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_8i5zodf_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_8i5zodfDS_Id",
					"columns": [
						{
							"id": "93a46128-fac8-9795-7527-32494809aa40",
							"code": "GridDetail_8i5zodfDS_Title",
							"caption": "#ResourceString(GridDetail_8i5zodfDS_Title)#",
							"dataValueType": 30
						},
						{
							"id": "dfddb8e5-d079-ca6b-b142-ab56732a798d",
							"code": "GridDetail_8i5zodfDS_StartDate",
							"path": "StartDate",
							"caption": "#ResourceString(GridDetail_8i5zodfDS_StartDate)#",
							"dataValueType": 7,
							"width": 254
						},
						{
							"id": "10082999-34cd-3a34-de7f-44eb225a0e78",
							"code": "GridDetail_8i5zodfDS_Status",
							"path": "Status",
							"caption": "#ResourceString(GridDetail_8i5zodfDS_Status)#",
							"dataValueType": 10,
							"referenceSchemaName": "ActivityStatus"
						}
					],
					"bulkActions": []
				},
				"parentName": "GridContainer_3iqpoem",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ActivitiesList_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_8i5zodfDS",
							"filters": "$GridDetail_8i5zodf | crt.ToCollectionFilters : 'GridDetail_8i5zodf' : $GridDetail_8i5zodf_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_8i5zodf_SelectionState"
						}
					}
				},
				"parentName": "ActivitiesList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ExpansionPanel_ned5ush",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ExpansionPanel_ned5ush_title)#",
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
				"parentName": "HistoryTab",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridContainer_d7oeoo9",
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
				"parentName": "ExpansionPanel_ned5ush",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_28getml",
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
				"parentName": "GridContainer_d7oeoo9",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_6cfpfbf",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_6cfpfbf_caption)#",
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
							"dataSourceName": "GridDetail_2jc0z7uDS"
						}
					}
				},
				"parentName": "FlexContainer_28getml",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_vnn64o6",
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
				"parentName": "ExpansionPanel_ned5ush",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "EmailsList",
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
						},
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					},
					"items": "$GridDetail_2jc0z7u",
					"activeRow": "$GridDetail_2jc0z7u_ActiveRow",
					"selectionState": "$GridDetail_2jc0z7u_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_2jc0z7u_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_2jc0z7uDS_Id",
					"columns": [
						{
							"id": "c8d27c6f-bd66-b58b-a2de-5e15dba98be6",
							"code": "GridDetail_2jc0z7uDS_Title",
							"caption": "#ResourceString(GridDetail_2jc0z7uDS_Title)#",
							"dataValueType": 30,
							"width": 519.9985656738281
						},
						{
							"id": "f2e717ba-0831-2ef8-7146-cbde1ab2805a",
							"code": "GridDetail_2jc0z7uDS_Sender",
							"path": "Sender",
							"caption": "#ResourceString(GridDetail_2jc0z7uDS_Sender)#",
							"dataValueType": 28
						}
					],
					"bulkActions": []
				},
				"parentName": "GridContainer_vnn64o6",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_2jc0z7u_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_2jc0z7uDS",
							"filters": "$GridDetail_2jc0z7u | crt.ToCollectionFilters : 'GridDetail_2jc0z7u' : $GridDetail_2jc0z7u_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_2jc0z7u_SelectionState"
						}
					}
				},
				"parentName": "EmailsList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "JobsTab",
				"values": {
					"type": "crt.TabContainer",
					"tools": [],
					"items": [],
					"caption": "#ResourceString(TabContainer_bsi9kka_caption)#",
					"iconPosition": "left-icon",
					"visible": true,
					"icon": "bag-tab-icon"
				},
				"parentName": "CardToggleTabPanel",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "FlexContainer_vxrd26m",
				"values": {
					"type": "crt.FlexContainer",
					"direction": "row",
					"alignItems": "center",
					"items": []
				},
				"parentName": "JobsTab",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "JobTabLabel",
				"values": {
					"type": "crt.Label",
					"caption": "#MacrosTemplateString(#ResourceString(JobTabLabel_caption)#)#",
					"labelType": "headline-3",
					"labelThickness": "default",
					"labelEllipsis": false,
					"labelColor": "#0D2E4E",
					"labelBackgroundColor": "transparent",
					"labelTextAlign": "start",
					"visible": true
				},
				"parentName": "FlexContainer_vxrd26m",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_v2tylay",
				"values": {
					"type": "crt.FlexContainer",
					"items": [],
					"direction": "column"
				},
				"parentName": "JobsTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "JobTitle",
				"values": {
					"layoutConfig": {},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.JobTitle",
					"labelPosition": "above",
					"control": "$JobTitle",
					"visible": true,
					"placeholder": "#ResourceString(JobTitle_placeholder)#",
					"tooltip": "",
					"readonly": false
				},
				"parentName": "FlexContainer_v2tylay",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcMacroJobField",
				"values": {
					"layoutConfig": {},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcMacroJobField_73tpi74",
					"labelPosition": "above",
					"control": "$PDS_BtcMacroJobField_73tpi74",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List",
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "FlexContainer_v2tylay",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "addRecord_wdoijmk",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_wdoijmk_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcMacroJobField",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcJobText",
				"values": {
					"layoutConfig": {},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcJobText_yi2oczn",
					"labelPosition": "above",
					"control": "$PDS_BtcJobText_yi2oczn",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "FlexContainer_v2tylay",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "Id3Job",
				"values": {
					"layoutConfig": {},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcJobId3",
					"labelPosition": "above",
					"control": "$PDS_BtcJobId3",
					"visible": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "FlexContainer_v2tylay",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "BtcContactUsersGroup3",
				"values": {
					"layoutConfig": {},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcContactUsersGroup3",
					"labelPosition": "above",
					"control": "$PDS_BtcContactUsersGroup3",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List",
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "FlexContainer_v2tylay",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "addRecord_2z9f5c3",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_2z9f5c3_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcContactUsersGroup3",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcSalesGroupHead",
				"values": {
					"layoutConfig": {},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcSalesGroupHead",
					"labelPosition": "above",
					"control": "$PDS_BtcSalesGroupHead",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "FlexContainer_v2tylay",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "addRecord_4aotqpy",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_4aotqpy_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcSalesGroupHead",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcSalesUnit",
				"values": {
					"layoutConfig": {},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcSalesUnit",
					"labelPosition": "above",
					"control": "$PDS_BtcSalesUnit",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "FlexContainer_v2tylay",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "addRecord_bk0tr1x",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_bk0tr1x_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcSalesUnit",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcSalesDirections",
				"values": {
					"layoutConfig": {},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcSalesDirections",
					"labelPosition": "above",
					"control": "$PDS_BtcSalesDirections",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List",
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "FlexContainer_v2tylay",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "addRecord_dsv9c00",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_dsv9c00_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcSalesDirections",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcSalesDirectionHead",
				"values": {
					"layoutConfig": {},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcSalesDirectionHead",
					"labelPosition": "above",
					"control": "$PDS_BtcSalesDirectionHead",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "FlexContainer_v2tylay",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "insert",
				"name": "addRecord_4e5eghk",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_4e5eghk_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcSalesDirectionHead",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcSupportGroup",
				"values": {
					"layoutConfig": {},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcSupportGroup_10vihkg",
					"labelPosition": "above",
					"control": "$PDS_BtcSupportGroup_10vihkg",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List",
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "FlexContainer_v2tylay",
				"propertyName": "items",
				"index": 9
			},
			{
				"operation": "insert",
				"name": "addRecord_j30khcu",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_j30khcu_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcSupportGroup",
				"propertyName": "listActions",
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
					"GridDetail_8j4v8le": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_8j4v8leDS"
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_8j4v8leDS_LeadType": {
									"modelConfig": {
										"path": "GridDetail_8j4v8leDS.LeadType"
									}
								},
								"GridDetail_8j4v8leDS_QualifyStatus": {
									"modelConfig": {
										"path": "GridDetail_8j4v8leDS.QualifyStatus"
									}
								},
								"GridDetail_8j4v8leDS_LeadTypeStatus": {
									"modelConfig": {
										"path": "GridDetail_8j4v8leDS.LeadTypeStatus"
									}
								},
								"GridDetail_8j4v8leDS_Id": {
									"modelConfig": {
										"path": "GridDetail_8j4v8leDS.Id"
									}
								}
							}
						}
					},
					"Job": {
						"modelConfig": {
							"path": "PDS.Job"
						}
					},
					"Job_BtcJobId3": {
						"modelConfig": {
							"path": "PDS.Job_BtcJobId3"
						}
					},
					"BtcContactUsersGroup3_BtcSalesUnit": {
						"modelConfig": {
							"path": "PDS.BtcContactUsersGroup3_BtcSalesUnit"
						}
					},
					"BtcContactUsersGroup3_BtcSalesDirection": {
						"modelConfig": {
							"path": "PDS.BtcContactUsersGroup3_BtcSalesDirection"
						}
					},
					"BtcContactUsersGroup3_BtcSalesDirectionHead": {
						"modelConfig": {
							"path": "PDS.BtcContactUsersGroup3_BtcSalesDirectionHead"
						}
					},
					"BtcContactUsersGroup3_BtcSalesGroupHead": {
						"modelConfig": {
							"path": "PDS.BtcContactUsersGroup3_BtcSalesGroupHead"
						}
					},
					"PDS_EdlIsMobilePhoneVerified_uh9kjwg": {
						"modelConfig": {
							"path": "PDS.EdlIsMobilePhoneVerified"
						}
					},
					"PDS_BtcBitrixId_gkocpnt": {
						"modelConfig": {
							"path": "PDS.BtcBitrixId"
						}
					},
					"PDS_BtcPINCode_avfljs6": {
						"modelConfig": {
							"path": "PDS.BtcPINCode"
						}
					},
					"PDS_BtcIPN_8qwftnl": {
						"modelConfig": {
							"path": "PDS.BtcIPN"
						}
					},
					"PDS_BtcCorporateClient_7i5vfsr": {
						"modelConfig": {
							"path": "PDS.BtcCorporateClient"
						}
					},
					"PDS_BtcLPR_f5n2ry5": {
						"modelConfig": {
							"path": "PDS.BtcLPR"
						}
					},
					"PDS_BtcEmailVerified_7bbq61z": {
						"modelConfig": {
							"path": "PDS.BtcEmailVerified"
						}
					},
					"PDS_BtcEmailVerification_49tgtg8": {
						"modelConfig": {
							"path": "PDS.BtcEmailVerification"
						},
						"validators": {
							"EmailVerificationFormatValidator": {
								"type": "edl.EmailVerificationFormatValidator",
								"params": {
									"message": "#ResourceString(InvalidFormatError)#"
								}
							}
						}
					},
					"PDS_BtcContactNote_togd5yc": {
						"modelConfig": {
							"path": "PDS.BtcContactNote"
						}
					},
					"GridDetail_8nd56oe": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_8nd56oeDS"
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_8nd56oeDS_BtcUcdNumber": {
									"modelConfig": {
										"path": "GridDetail_8nd56oeDS.BtcUcdNumber"
									}
								},
								"GridDetail_8nd56oeDS_BtcUcdProductCode": {
									"modelConfig": {
										"path": "GridDetail_8nd56oeDS.BtcUcdProductCode"
									}
								},
								"GridDetail_8nd56oeDS_BtcUcdProduct": {
									"modelConfig": {
										"path": "GridDetail_8nd56oeDS.BtcUcdProduct"
									}
								},
								"GridDetail_8nd56oeDS_BtcUcdStartDate": {
									"modelConfig": {
										"path": "GridDetail_8nd56oeDS.BtcUcdStartDate"
									}
								},
								"GridDetail_8nd56oeDS_Id": {
									"modelConfig": {
										"path": "GridDetail_8nd56oeDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_1jq8upw": {
						"isCollection": true,
						"modelConfig": {
							"path": "UCDActivatedListDS"
						},
						"viewModelConfig": {
							"attributes": {
								"UCDActivatedListDS_BtcUcdNumber": {
									"modelConfig": {
										"path": "UCDActivatedListDS.BtcUcdNumber"
									}
								},
								"UCDActivatedListDS_BtcUcdProductCode": {
									"modelConfig": {
										"path": "UCDActivatedListDS.BtcUcdProductCode"
									}
								},
								"UCDActivatedListDS_BtcUcdProduct": {
									"modelConfig": {
										"path": "UCDActivatedListDS.BtcUcdProduct"
									}
								},
								"UCDActivatedListDS_BtcUcdStartDate": {
									"modelConfig": {
										"path": "UCDActivatedListDS.BtcUcdStartDate"
									}
								},
								"UCDActivatedListDS_Id": {
									"modelConfig": {
										"path": "UCDActivatedListDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_zugks0i": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_zugks0iDS"
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_zugks0iDS_BtcUcdNumber": {
									"modelConfig": {
										"path": "GridDetail_zugks0iDS.BtcUcdNumber"
									}
								},
								"GridDetail_zugks0iDS_BtcUcdProductCode": {
									"modelConfig": {
										"path": "GridDetail_zugks0iDS.BtcUcdProductCode"
									}
								},
								"GridDetail_zugks0iDS_BtcUcdProduct": {
									"modelConfig": {
										"path": "GridDetail_zugks0iDS.BtcUcdProduct"
									}
								},
								"GridDetail_zugks0iDS_BtcUcdStartDate": {
									"modelConfig": {
										"path": "GridDetail_zugks0iDS.BtcUcdStartDate"
									}
								},
								"GridDetail_zugks0iDS_Id": {
									"modelConfig": {
										"path": "GridDetail_zugks0iDS.Id"
									}
								}
							}
						}
					},
					"PDS_BtcJobId3": {
						"modelConfig": {
							"path": "PDS.BtcJobId3"
						}
					},
					"PDS_BtcJobText_yi2oczn": {
						"modelConfig": {
							"path": "PDS.BtcJobText"
						}
					},
					"PDS_BtcMacroJobField_73tpi74": {
						"modelConfig": {
							"path": "PDS.BtcMacroJobField"
						}
					},
					"PDS_BtcContactUsersGroup3": {
						"modelConfig": {
							"path": "PDS.BtcContactUsersGroup3"
						}
					},
					"PDS_BtcSalesDirections": {
						"modelConfig": {
							"path": "PDS.BtcSalesDirections"
						}
					},
					"PDS_BtcSalesUnit": {
						"modelConfig": {
							"path": "PDS.BtcSalesUnit"
						}
					},
					"PDS_BtcSalesGroupHead": {
						"modelConfig": {
							"path": "PDS.BtcSalesGroupHead"
						}
					},
					"PDS_BtcSalesDirectionHead": {
						"modelConfig": {
							"path": "PDS.BtcSalesDirectionHead"
						}
					},
					"PDS_BtcSupportGroup_10vihkg": {
						"modelConfig": {
							"path": "PDS.BtcSupportGroup"
						}
					},
					"PDS_Job_dsgful8": {
						"modelConfig": {
							"path": "PDS.Job"
						}
					},
					"PDS_BtcCaseCategory_d3vyf1v": {
						"modelConfig": {
							"path": "PDS.BtcCaseCategory"
						}
					},
					"PDS_BtcServiceItem_w8s7rqj": {
						"modelConfig": {
							"path": "PDS.BtcServiceItem"
						}
					},
					"PDS_BtcOrder_vhlolwe": {
						"modelConfig": {
							"path": "PDS.BtcOrder"
						}
					},
					"PDS_BtcSymptoms_mx74q7g": {
						"modelConfig": {
							"path": "PDS.BtcSymptoms"
						}
					},
					"GridDetail_xhgtzni": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_xhgtzniDS"
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_xhgtzniDS_Number": {
									"modelConfig": {
										"path": "GridDetail_xhgtzniDS.Number"
									}
								},
								"GridDetail_xhgtzniDS_Id": {
									"modelConfig": {
										"path": "GridDetail_xhgtzniDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_oacynxo": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_oacynxoDS"
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_oacynxoDS_Number": {
									"modelConfig": {
										"path": "GridDetail_oacynxoDS.Number"
									}
								},
								"GridDetail_oacynxoDS_Type": {
									"modelConfig": {
										"path": "GridDetail_oacynxoDS.Type"
									}
								},
								"GridDetail_oacynxoDS_StartDate": {
									"modelConfig": {
										"path": "GridDetail_oacynxoDS.StartDate"
									}
								},
								"GridDetail_oacynxoDS_State": {
									"modelConfig": {
										"path": "GridDetail_oacynxoDS.State"
									}
								},
								"GridDetail_oacynxoDS_Id": {
									"modelConfig": {
										"path": "GridDetail_oacynxoDS.Id"
									}
								}
							}
						}
					},
					"PDS_AccountType": {
						"modelConfig": {
							"path": "PDS.AccountType"
						}
					},
					"PDS_AccountPhone": {
						"modelConfig": {
							"path": "PDS.AccountPhone"
						}
					},
					"GridDetail_hd9ws49": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_hd9ws49DS"
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_hd9ws49DS_Number": {
									"modelConfig": {
										"path": "GridDetail_hd9ws49DS.Number"
									}
								},
								"GridDetail_hd9ws49DS_Date": {
									"modelConfig": {
										"path": "GridDetail_hd9ws49DS.Date"
									}
								},
								"GridDetail_hd9ws49DS_PrimaryPaymentAmount": {
									"modelConfig": {
										"path": "GridDetail_hd9ws49DS.PrimaryPaymentAmount"
									}
								},
								"GridDetail_hd9ws49DS_Owner": {
									"modelConfig": {
										"path": "GridDetail_hd9ws49DS.Owner"
									}
								},
								"GridDetail_hd9ws49DS_Status": {
									"modelConfig": {
										"path": "GridDetail_hd9ws49DS.Status"
									}
								},
								"GridDetail_hd9ws49DS_Id": {
									"modelConfig": {
										"path": "GridDetail_hd9ws49DS.Id"
									}
								}
							}
						}
					},
					"PageParameters_IsSalesManager": {
						"modelConfig": {
							"path": "PageParameters.IsSalesManager"
						}
					},
					"PageParameters_IsCurrentUserAdmin": {
						"modelConfig": {
							"path": "PageParameters.IsCurrentUserAdmin"
						}
					},
					"PageParameters_IsCurrentUserAnalyst": {
						"modelConfig": {
							"path": "PageParameters.IsCurrentUserAnalyst"
						}
					},
					"GridDetail_yks56q4": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_yks56q4DS",
							"filterAttributes": [
								{
									"loadOnChange": true,
									"name": "GridDetail_yks56q4_PredefinedFilter"
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_yks56q4DS_Name": {
									"modelConfig": {
										"path": "GridDetail_yks56q4DS.Name"
									}
								},
								"GridDetail_yks56q4DS_Notes": {
									"modelConfig": {
										"path": "GridDetail_yks56q4DS.Notes"
									}
								},
								"GridDetail_yks56q4DS_Product": {
									"modelConfig": {
										"path": "GridDetail_yks56q4DS.Product"
									}
								},
								"GridDetail_yks56q4DS_CustomProduct": {
									"modelConfig": {
										"path": "GridDetail_yks56q4DS.CustomProduct"
									}
								},
								"GridDetail_yks56q4DS_Id": {
									"modelConfig": {
										"path": "GridDetail_yks56q4DS.Id"
									}
								}
							}
						}
					},
					"GridDetail_yks56q4_PredefinedFilter": {
						"value": {
							"items": {
								"0ae46c85-9f85-49fa-ba73-b867f05b2202": {
									"filterType": 4,
									"comparisonType": 3,
									"isEnabled": true,
									"trimDateTimeParameterToDate": false,
									"leftExpression": {
										"expressionType": 0,
										"columnPath": "Product.BtcLeadProduct.BtcMainProduct2.BtcMainProductType"
									},
									"isAggregative": false,
									"dataValueType": 10,
									"referenceSchemaName": "BtcMainProductType",
									"rightExpressions": [
										{
											"expressionType": 2,
											"parameter": {
												"dataValueType": 10,
												"value": {
													"Name": "Семінари",
													"Id": "99992a76-e28b-49af-b796-1aa068842ed6",
													"value": "99992a76-e28b-49af-b796-1aa068842ed6",
													"displayValue": "Семінари"
												}
											}
										},
										{
											"expressionType": 2,
											"parameter": {
												"dataValueType": 10,
												"value": {
													"Name": "Школа",
													"Id": "5e33103c-8abb-476e-9a00-f54db5597ab1",
													"value": "5e33103c-8abb-476e-9a00-f54db5597ab1",
													"displayValue": "Школа"
												}
											}
										}
									]
								}
							},
							"logicalOperation": 1,
							"isEnabled": true,
							"filterType": 6,
							"rootSchemaName": "OrderProduct"
						}
					},
					"GridDetail_isldszf": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_isldszfDS"
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_isldszfDS_Direction": {
									"modelConfig": {
										"path": "GridDetail_isldszfDS.Direction"
									}
								},
								"GridDetail_isldszfDS_HasAccessToDirectionBase": {
									"modelConfig": {
										"path": "GridDetail_isldszfDS.HasAccessToDirectionBase"
									}
								},
								"GridDetail_isldszfDS_IsSubscribedToEmailNewsletter": {
									"modelConfig": {
										"path": "GridDetail_isldszfDS.IsSubscribedToEmailNewsletter"
									}
								},
								"GridDetail_isldszfDS_SubscriptionStatusSource": {
									"modelConfig": {
										"path": "GridDetail_isldszfDS.SubscriptionStatusSource"
									}
								},
								"GridDetail_isldszfDS_Id": {
									"modelConfig": {
										"path": "GridDetail_isldszfDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_m0erm44": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_m0erm44DS"
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_m0erm44DS_CreatedBy": {
									"modelConfig": {
										"path": "GridDetail_m0erm44DS.CreatedBy"
									}
								},
								"GridDetail_m0erm44DS_CreatedOn": {
									"modelConfig": {
										"path": "GridDetail_m0erm44DS.CreatedOn"
									}
								},
								"GridDetail_m0erm44DS_Direction": {
									"modelConfig": {
										"path": "GridDetail_m0erm44DS.Direction"
									}
								},
								"GridDetail_m0erm44DS_CallerId": {
									"modelConfig": {
										"path": "GridDetail_m0erm44DS.CallerId"
									}
								},
								"GridDetail_m0erm44DS_CalledId": {
									"modelConfig": {
										"path": "GridDetail_m0erm44DS.CalledId"
									}
								},
								"GridDetail_m0erm44DS_Duration": {
									"modelConfig": {
										"path": "GridDetail_m0erm44DS.Duration"
									}
								},
								"GridDetail_m0erm44DS_Account": {
									"modelConfig": {
										"path": "GridDetail_m0erm44DS.Account"
									}
								},
								"GridDetail_m0erm44DS_Id": {
									"modelConfig": {
										"path": "GridDetail_m0erm44DS.Id"
									}
								}
							}
						}
					},
					"GridDetail_8i5zodf": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_8i5zodfDS",
							"filterAttributes": [
								{
									"loadOnChange": true,
									"name": "GridDetail_8i5zodf_PredefinedFilter"
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_8i5zodfDS_Title": {
									"modelConfig": {
										"path": "GridDetail_8i5zodfDS.Title"
									}
								},
								"GridDetail_8i5zodfDS_StartDate": {
									"modelConfig": {
										"path": "GridDetail_8i5zodfDS.StartDate"
									}
								},
								"GridDetail_8i5zodfDS_Status": {
									"modelConfig": {
										"path": "GridDetail_8i5zodfDS.Status"
									}
								},
								"GridDetail_8i5zodfDS_Id": {
									"modelConfig": {
										"path": "GridDetail_8i5zodfDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_8i5zodf_PredefinedFilter": {
						"value": {
							"items": {
								"7dbe8ed7-cfa9-4050-98c3-319527e45b98": {
									"filterType": 1,
									"comparisonType": 3,
									"isEnabled": true,
									"trimDateTimeParameterToDate": false,
									"leftExpression": {
										"expressionType": 0,
										"columnPath": "BtcIsArchival"
									},
									"isAggregative": false,
									"dataValueType": 12,
									"rightExpression": {
										"expressionType": 2,
										"parameter": {
											"dataValueType": 12,
											"value": false
										}
									}
								},
								"7963a1cc-683d-455c-8b20-c6bd59e9a54d": {
									"filterType": 4,
									"comparisonType": 4,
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
					"GridDetail_2jc0z7u": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_2jc0z7uDS",
							"filterAttributes": [
								{
									"loadOnChange": true,
									"name": "GridDetail_2jc0z7u_PredefinedFilter"
								}
							],
							"sortingConfig": {
								"default": [
									{
										"direction": "desc",
										"columnName": "Title"
									}
								]
							}
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_2jc0z7uDS_Title": {
									"modelConfig": {
										"path": "GridDetail_2jc0z7uDS.Title"
									}
								},
								"GridDetail_2jc0z7uDS_Sender": {
									"modelConfig": {
										"path": "GridDetail_2jc0z7uDS.Sender"
									}
								},
								"GridDetail_2jc0z7uDS_Id": {
									"modelConfig": {
										"path": "GridDetail_2jc0z7uDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_2jc0z7u_PredefinedFilter": {
						"value": {
							"items": {
								"bf4d7b87-d34e-4d13-8092-1a9f6618364b": {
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
								},
								"6db99269-add8-4afa-9489-7fe4e3ac9f9f": {
									"filterType": 1,
									"comparisonType": 3,
									"isEnabled": true,
									"trimDateTimeParameterToDate": false,
									"leftExpression": {
										"expressionType": 0,
										"columnPath": "BtcIsArchival"
									},
									"isAggregative": false,
									"dataValueType": 12,
									"rightExpression": {
										"expressionType": 2,
										"parameter": {
											"dataValueType": 12,
											"value": false
										}
									}
								}
							},
							"logicalOperation": 0,
							"isEnabled": true,
							"filterType": 6,
							"rootSchemaName": "Activity"
						}
					},
					"PDS_DoNotUseEmail_t8msrrj": {
						"modelConfig": {
							"path": "PDS.DoNotUseEmail"
						}
					},
					"PDS_DoNotUseSms_vylztea": {
						"modelConfig": {
							"path": "PDS.DoNotUseSms"
						}
					},
					"PDS_DoNotUseCall_f6ldmbw": {
						"modelConfig": {
							"path": "PDS.DoNotUseCall"
						}
					},
					"PDS_DoNotUseMail_7s18qqi": {
						"modelConfig": {
							"path": "PDS.DoNotUseMail"
						}
					}
				}
			},
			{
				"operation": "remove",
				"path": [
					"attributes",
					"CareerList",
					"viewModelConfig",
					"attributes"
				],
				"properties": [
					"CareerListDS_Department"
				]
			},
			{
				"operation": "merge",
				"path": [
					"attributes",
					"CareerList",
					"viewModelConfig",
					"attributes"
				],
				"values": {
					"CareerListDS_Primary": {
						"modelConfig": {
							"path": "CareerListDS.Primary"
						}
					}
				}
			},
			{
				"operation": "merge",
				"path": [
					"attributes",
					"OrderList",
					"modelConfig"
				],
				"values": {
					"filterAttributes": []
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
					"GridDetail_8j4v8leDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "Lead",
							"attributes": {
								"LeadType": {
									"path": "LeadType"
								},
								"QualifyStatus": {
									"path": "QualifyStatus"
								},
								"LeadTypeStatus": {
									"path": "LeadTypeStatus"
								}
							}
						}
					},
					"GridDetail_8nd56oeDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "BtcLicenses",
							"attributes": {
								"BtcUcdNumber": {
									"path": "BtcUcdNumber"
								},
								"BtcUcdProductCode": {
									"path": "BtcUcdProductCode"
								},
								"BtcUcdProduct": {
									"path": "BtcUcdProduct"
								},
								"BtcUcdStartDate": {
									"path": "BtcUcdStartDate"
								}
							}
						}
					},
					"UCDActivatedListDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "BtcLicenses",
							"attributes": {
								"BtcUcdNumber": {
									"path": "BtcUcdNumber"
								},
								"BtcUcdProductCode": {
									"path": "BtcUcdProductCode"
								},
								"BtcUcdProduct": {
									"path": "BtcUcdProduct"
								},
								"BtcUcdStartDate": {
									"path": "BtcUcdStartDate"
								}
							}
						}
					},
					"GridDetail_zugks0iDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "BtcLicenses",
							"attributes": {
								"BtcUcdNumber": {
									"path": "BtcUcdNumber"
								},
								"BtcUcdProductCode": {
									"path": "BtcUcdProductCode"
								},
								"BtcUcdProduct": {
									"path": "BtcUcdProduct"
								},
								"BtcUcdStartDate": {
									"path": "BtcUcdStartDate"
								}
							}
						}
					},
					"GridDetail_xhgtzniDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "Case",
							"attributes": {
								"Number": {
									"path": "Number"
								}
							}
						}
					},
					"GridDetail_oacynxoDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "Contract",
							"attributes": {
								"Number": {
									"path": "Number"
								},
								"Type": {
									"path": "Type"
								},
								"StartDate": {
									"path": "StartDate"
								},
								"State": {
									"path": "State"
								}
							}
						}
					},
					"GridDetail_hd9ws49DS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "Order",
							"attributes": {
								"Number": {
									"path": "Number"
								},
								"Date": {
									"path": "Date"
								},
								"PrimaryPaymentAmount": {
									"path": "PrimaryPaymentAmount"
								},
								"Owner": {
									"path": "Owner"
								},
								"Status": {
									"path": "Status"
								}
							}
						}
					},
					"GridDetail_yks56q4DS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "OrderProduct",
							"attributes": {
								"Name": {
									"path": "Name"
								},
								"Notes": {
									"path": "Notes"
								},
								"Product": {
									"path": "Product"
								},
								"CustomProduct": {
									"path": "CustomProduct"
								}
							}
						}
					},
					"GridDetail_isldszfDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "EdlDirectionInContact",
							"attributes": {
								"Direction": {
									"path": "Direction"
								},
								"HasAccessToDirectionBase": {
									"path": "HasAccessToDirectionBase"
								},
								"IsSubscribedToEmailNewsletter": {
									"path": "IsSubscribedToEmailNewsletter"
								},
								"SubscriptionStatusSource": {
									"path": "SubscriptionStatusSource"
								}
							}
						}
					},
					"GridDetail_m0erm44DS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "Call",
							"attributes": {
								"CreatedBy": {
									"path": "CreatedBy"
								},
								"CreatedOn": {
									"path": "CreatedOn"
								},
								"Direction": {
									"path": "Direction"
								},
								"CallerId": {
									"path": "CallerId"
								},
								"CalledId": {
									"path": "CalledId"
								},
								"Duration": {
									"path": "Duration"
								},
								"Account": {
									"path": "Account"
								}
							}
						}
					},
					"GridDetail_8i5zodfDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "Activity",
							"attributes": {
								"Title": {
									"path": "Title"
								},
								"StartDate": {
									"path": "StartDate"
								},
								"Status": {
									"path": "Status"
								}
							}
						}
					},
					"GridDetail_2jc0z7uDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "Activity",
							"attributes": {
								"Title": {
									"path": "Title"
								},
								"Sender": {
									"path": "Sender"
								}
							}
						}
					}
				}
			},
			{
				"operation": "remove",
				"path": [
					"dataSources",
					"PDS",
					"config",
					"attributes"
				],
				"properties": [
					"AccountIndustry",
					"AccountAccountCategory",
					"AccountWeb"
				]
			},
			{
				"operation": "merge",
				"path": [
					"dataSources",
					"PDS",
					"config",
					"attributes"
				],
				"values": {
					"AccountType": {
						"path": "Account.Type",
						"type": "ForwardReference"
					},
					"AccountPhone": {
						"path": "Account.Phone",
						"type": "ForwardReference"
					},
					"Job_BtcJobId3": {
						"path": "Job.BtcJobId3",
						"type": "ForwardReference"
					},
					"BtcContactUsersGroup3_BtcSalesUnit": {
						"path": "BtcContactUsersGroup3.BtcSalesUnit",
						"type": "ForwardReference"
					},
					"BtcContactUsersGroup3_BtcSalesDirection": {
						"path": "BtcContactUsersGroup3.BtcSalesDirection",
						"type": "ForwardReference"
					},
					"BtcContactUsersGroup3_BtcSalesDirectionHead": {
						"path": "BtcContactUsersGroup3.BtcSalesDirectionHead",
						"type": "ForwardReference"
					},
					"BtcContactUsersGroup3_BtcSalesGroupHead": {
						"path": "BtcContactUsersGroup3.BtcSalesGroupHead",
						"type": "ForwardReference"
					}
				}
			},
			{
				"operation": "remove",
				"path": [
					"dataSources",
					"CareerListDS",
					"config",
					"attributes"
				],
				"properties": [
					"Department"
				]
			},
			{
				"operation": "merge",
				"path": [
					"dataSources",
					"CareerListDS",
					"config",
					"attributes"
				],
				"values": {
					"Primary": {
						"path": "Primary"
					}
				}
			},
			{
				"operation": "remove",
				"path": [
					"dependencies"
				],
				"properties": [
					"MrktLeadListDS",
					"OrderListDS"
				]
			},
			{
				"operation": "merge",
				"path": [
					"dependencies"
				],
				"values": {
					"GridDetail_8j4v8leDS": [
						{
							"attributePath": "QualifiedContact",
							"relationPath": "PDS.Id"
						}
					],
					"GridDetail_8nd56oeDS": [
						{
							"attributePath": "BtcLookup1",
							"relationPath": "PDS.Id"
						}
					],
					"UCDActivatedListDS": [
						{
							"attributePath": "BtcReceiver",
							"relationPath": "PDS.Id"
						}
					],
					"GridDetail_zugks0iDS": [
						{
							"attributePath": "BtcUcdContact",
							"relationPath": "PDS.Id"
						}
					],
					"GridDetail_oacynxoDS": [
						{
							"attributePath": "BtcContact",
							"relationPath": "PDS.Id"
						}
					],
					"GridDetail_hd9ws49DS": [
						{
							"attributePath": "Contact",
							"relationPath": "PDS.Id"
						}
					],
					"GridDetail_yks56q4DS": [
						{
							"attributePath": "BtcContact",
							"relationPath": "PDS.Id"
						}
					],
					"GridDetail_isldszfDS": [
						{
							"attributePath": "Contact",
							"relationPath": "PDS.Id"
						}
					],
					"GridDetail_m0erm44DS": [
						{
							"attributePath": "Contact",
							"relationPath": "PDS.Id"
						}
					],
					"GridDetail_8i5zodfDS": [
						{
							"attributePath": "[ActivityParticipant:Activity].Participant.Id",
							"relationPath": "PDS.Id"
						}
					],
					"GridDetail_2jc0z7uDS": [
						{
							"attributePath": "[ActivityParticipant:Activity].Participant.Id",
							"relationPath": "PDS.Id"
						}
					]
				}
			}
		]/**SCHEMA_MODEL_CONFIG_DIFF*/,
		handlers: /**SCHEMA_HANDLERS*/expertus.ui.pages.Contacts_FormPage()/**SCHEMA_HANDLERS*/,
		converters: /**SCHEMA_CONVERTERS*/{}/**SCHEMA_CONVERTERS*/,
		validators: /**SCHEMA_VALIDATORS*/{
			"edl.EmailVerificationFormatValidator": {
				"validator": function (config) {
					return function (control) {
						const regEx = /[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?/;
						return control.value && !regEx.test(control.value) ? {
							"edl.EmailVerificationFormatValidator": { message: config.message }
						} : null;
					};
				},
				"params": [
					{
						"name": "message"
					}
				],
				"async": false
			}
		}/**SCHEMA_VALIDATORS*/
	};
});