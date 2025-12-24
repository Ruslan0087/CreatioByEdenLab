define("Leads_FormPage", /**SCHEMA_DEPS*/["@expertus"]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/(expertus)/**SCHEMA_ARGS*/ {
	return {
		viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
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
					"borderRadius": "none",
					"alignItems": "stretch"
				}
			},
			{
				"operation": "remove",
				"name": "Status"
			},
			{
				"operation": "remove",
				"name": "LeadTypeDetails"
			},
			{
				"operation": "remove",
				"name": "OverviewTab"
			},
			{
				"operation": "remove",
				"name": "OverviewFieldsFlexContainer"
			},
			{
				"operation": "remove",
				"name": "OverviewFieldsContainer"
			},
			{
				"operation": "merge",
				"name": "LeadType",
				"values": {
					"label": "$Resources.Strings.PDS_LeadType_ru9vccd",
					"labelPosition": "above",
					"control": "$PDS_LeadType_ru9vccd",
					"readonly": true
				}
			},
			{
				"operation": "move",
				"name": "LeadType",
				"parentName": "SideAreaProfileFieldGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "remove",
				"name": "CreatedOn",
				"properties": [
					"layoutConfig",
					"readonly"
				]
			},
			{
				"operation": "merge",
				"name": "CreatedOn",
				"values": {
					"label": "$Resources.Strings.PDS_CreatedOn_i072jmf",
					"control": "$PDS_CreatedOn_i072jmf",
					"visible": false,
					"placeholder": "",
					"tooltip": ""
				}
			},
			{
				"operation": "move",
				"name": "CreatedOn",
				"parentName": "SideAreaProfileFieldFlexContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "merge",
				"name": "QualifiedContact",
				"values": {
					"layoutConfig": {},
					"label": "$Resources.Strings.PDS_QualifiedContact_lwemf86",
					"control": "$PDS_QualifiedContact_lwemf86"
				}
			},
			{
				"operation": "move",
				"name": "QualifiedContact",
				"parentName": "CustomerInfoFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "remove",
				"name": "addRecord_icp70f0"
			},
			{
				"operation": "remove",
				"name": "QualifiedAccount",
				"properties": [
					"layoutConfig"
				]
			},
			{
				"operation": "merge",
				"name": "QualifiedAccount",
				"values": {
					"label": "$Resources.Strings.PDS_QualifiedAccount_ptyev3x",
					"control": "$PDS_QualifiedAccount_ptyev3x"
				}
			},
			{
				"operation": "move",
				"name": "QualifiedAccount",
				"parentName": "CustomerInfoFlexContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "remove",
				"name": "addRecord_hd0i1qq"
			},
			{
				"operation": "remove",
				"name": "LeadName"
			},
			{
				"operation": "remove",
				"name": "Group"
			},
			{
				"operation": "remove",
				"name": "Owner",
				"properties": [
					"layoutConfig"
				]
			},
			{
				"operation": "merge",
				"name": "Owner",
				"values": {
					"label": "$Resources.Strings.PDS_Owner_rz048li",
					"control": "$PDS_Owner_rz048li",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				}
			},
			{
				"operation": "move",
				"name": "Owner",
				"parentName": "SideAreaProfileFieldFlexContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "remove",
				"name": "addRecord_udcglv2"
			},
			{
				"operation": "remove",
				"name": "ContactChannel"
			},
			{
				"operation": "remove",
				"name": "ContactRegisterMethod"
			},
			{
				"operation": "remove",
				"name": "DetailsFlexContainer"
			},
			{
				"operation": "remove",
				"name": "Commentary"
			},
			{
				"operation": "insert",
				"name": "CreateOrderButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(CreateOrderButton_caption)#",
					"color": "default",
					"disabled": "$IsCreateOrderButtonDisabled",
					"size": "large",
					"iconPosition": "only-text",
					"clicked": {
						"request": "edl.CreateOrderRequest"
					},
					"clickMode": "default"
				},
				"parentName": "ActionButtonsContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "RunProcessButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(Button_nkyx5iv_caption)#",
					"color": "default",
					"disabled": false,
					"size": "large",
					"iconPosition": "only-icon",
					"visible": true,
					"icon": "process-button-icon",
					"clicked": {},
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "ActionButtonsContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "RunProcessMenuItemOperatorDemoAccess",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(MenuItem_u449itx_caption)#",
					"visible": true,
					"clicked": {
						"request": "crt.RunBusinessProcessRequest",
						"params": {
							"processName": "EdlLicensesOperatorsDemoProcess",
							"processRunType": "ForTheSelectedPage",
							"recordIdProcessParameterName": "LeadId"
						}
					}
				},
				"parentName": "RunProcessButton",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "RunProcessMenuItemCreatingLead",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(MenuItem_dmmd36u_caption)#",
					"visible": true,
					"clicked": {
						"request": "crt.RunBusinessProcessRequest",
						"params": {
							"processName": "EdlSubscriptionRenewalLeadContactQualificationProcess",
							"processRunType": "RegardlessOfThePage"
						}
					}
				},
				"parentName": "RunProcessButton",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "RunProcessMenuItemLeadsReanimation",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(MenuItem_1wm19wa_caption)#",
					"visible": true,
					"clicked": {
						"request": "crt.RunBusinessProcessRequest",
						"params": {
							"processName": "EdlDisqualifiedSubscriptionRenewalLeadReanimationProcess",
							"processRunType": "RegardlessOfThePage"
						}
					}
				},
				"parentName": "RunProcessButton",
				"propertyName": "menuItems",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "ProgressBarContainer",
				"values": {
					"type": "crt.FlexContainer",
					"direction": "column",
					"items": [],
					"fitContent": true,
					"padding": {
						"left": "small",
						"right": "small"
					}
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ProgressBarGridContainer",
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
				"index": 0
			},
			{
				"operation": "insert",
				"name": "LeadStageProgressBar",
				"values": {
					"type": "crt.EntityStageProgressBar",
					"saveOnChange": false,
					"askUserToChangeSchema": true,
					"entityName": "Lead",
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "ProgressBarGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "NextStepsExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(NextStepsExpansionPanel_title)#",
					"toggleType": "material",
					"togglePosition": "after",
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
					"fitContent": false,
					"visible": true,
					"alignItems": "stretch",
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "ProgressBarGridContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "NextStepsBtnGridContainer",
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
				"parentName": "NextStepsExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "NextStepsBtnFlexContainer",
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
				"parentName": "NextStepsBtnGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailAddNextStepBtn",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailAddNextStepBtn_caption)#",
					"icon": "add-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"visible": "$CardState | crt.IsEqual : 'edit'",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "NextStepsBtnFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CreateTaskBtn",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(CreateTaskBtn_caption)#",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.AddNextStepRequest",
						"params": {
							"entityName": "Activity"
						}
					}
				},
				"parentName": "GridDetailAddNextStepBtn",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CreateEmailBtn",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(CreateEmailBtn_caption)#",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.CreateEmailRequest"
					}
				},
				"parentName": "GridDetailAddNextStepBtn",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "NextStepsMiniCardGridContainer",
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
				"parentName": "NextStepsExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "NextSteps",
				"values": {
					"type": "crt.NextSteps",
					"masterSchemaId": "$Id",
					"cardState": "$CardState",
					"layoutConfig": {
						"colSpan": 2,
						"column": 1,
						"row": 1,
						"rowSpan": 1
					},
					"masterSchemaName": "Lead",
					"bindingColumns": []
				},
				"parentName": "NextStepsMiniCardGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "addRecord_4n8d4y6",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_4n8d4y6_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "Owner",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "LeadDisqualifyReason",
				"values": {
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_LeadDisqualifyReason_47k8t8z",
					"labelPosition": "auto",
					"control": "$PDS_LeadDisqualifyReason_47k8t8z",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": false,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "SideAreaProfileFieldFlexContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "addRecord_ntt1hqb",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_ntt1hqb_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "LeadDisqualifyReason",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "addRecord_lm5bzqo",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_lm5bzqo_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "QualifiedContact",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "addRecord_757ia0v",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_757ia0v_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "QualifiedAccount",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GeneralInfoTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(GeneralInfoTab_caption)#",
					"iconPosition": "only-text",
					"visible": true
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainerGeneralInfo",
				"values": {
					"type": "crt.GridContainer",
					"items": [],
					"rows": "minmax(32px, max-content)",
					"columns": [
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
				"parentName": "GeneralInfoTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "RegisterInfoControlGroup",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ExpansionPanel_4umo8ls_title)#",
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
				"parentName": "GridContainerGeneralInfo",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_hu08zc1",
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
				"parentName": "RegisterInfoControlGroup",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainerRegisterInfo",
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
				"parentName": "RegisterInfoControlGroup",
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
					"label": "$Resources.Strings.PDS_BtcCorporateClient_9bc5qyc",
					"labelPosition": "auto",
					"control": "$PDS_BtcCorporateClient_9bc5qyc",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerRegisterInfo",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "Contact",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_Contact_9yrap2o",
					"labelPosition": "auto",
					"control": "$PDS_Contact_9yrap2o",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerRegisterInfo",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "Account",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_Account_94ko1jw",
					"labelPosition": "auto",
					"control": "$PDS_Account_94ko1jw",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerRegisterInfo",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "BtcContactNote",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 5
					},
					"type": "crt.Input",
					"multiline": true,
					"label": "$Resources.Strings.PDS_BtcContactNote_je8rnck",
					"labelPosition": "auto",
					"control": "$PDS_BtcContactNote_je8rnck",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerRegisterInfo",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "BtcString1",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcString1_zrl25oo",
					"labelPosition": "auto",
					"control": "$PDS_BtcString1_zrl25oo",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": "#ResourceString(BtcString1_tooltip)#"
				},
				"parentName": "GridContainerRegisterInfo",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "BtcContragentPin",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcContragentPin_a7aheiy",
					"labelPosition": "auto",
					"control": "$PDS_BtcContragentPin_a7aheiy",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": "#ResourceString(BtcContragentPin_tooltip)#"
				},
				"parentName": "GridContainerRegisterInfo",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "BtcBitrixId",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 4,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.PDS_BtcBitrixId_q15zg87",
					"labelPosition": "auto",
					"control": "$PDS_BtcBitrixId_q15zg87",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerRegisterInfo",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "Email",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 5,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_Email_f0e1hnk",
					"labelPosition": "auto",
					"control": "$PDS_Email_f0e1hnk",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerRegisterInfo",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "MobilePhone",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 6,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_MobilePhone_og9g1j5",
					"labelPosition": "auto",
					"control": "$PDS_MobilePhone_og9g1j5",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerRegisterInfo",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "insert",
				"name": "Job",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 7,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_Job_5j3x1af",
					"labelPosition": "auto",
					"control": "$PDS_Job_5j3x1af",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerRegisterInfo",
				"propertyName": "items",
				"index": 9
			},
			{
				"operation": "insert",
				"name": "addRecord_jjqugl0",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_jjqugl0_caption)#",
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
				"name": "BtcJobTitle",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 8,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcJobTitle_60n26ep",
					"labelPosition": "auto",
					"control": "$PDS_BtcJobTitle_60n26ep",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerRegisterInfo",
				"propertyName": "items",
				"index": 10
			},
			{
				"operation": "insert",
				"name": "BtcDebitOrder",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 8,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcDebitOrder_0cnzrjl",
					"labelPosition": "auto",
					"control": "$PDS_BtcDebitOrder_0cnzrjl",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": false,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerRegisterInfo",
				"propertyName": "items",
				"index": 11
			},
			{
				"operation": "insert",
				"name": "addRecord_l8c9bj2",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_l8c9bj2_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcDebitOrder",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcJobId3",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 9,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcJobId3_fyh2xxt",
					"labelPosition": "auto",
					"control": "$PDS_BtcJobId3_fyh2xxt",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerRegisterInfo",
				"propertyName": "items",
				"index": 12
			},
			{
				"operation": "insert",
				"name": "BtcIsArchival",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 10,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.PDS_BtcIsArchival_v2ynxy3",
					"labelPosition": "auto",
					"control": "$PDS_BtcIsArchival_v2ynxy3",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerRegisterInfo",
				"propertyName": "items",
				"index": 13
			},
			{
				"operation": "insert",
				"name": "OperatorDemoAccessControlGroup",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 4,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ExpansionPanel_dlwu5i9_title)#",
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
				"parentName": "GeneralInfoTab",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridContainer_km91f3n",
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
				"parentName": "OperatorDemoAccessControlGroup",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainerOperatorDemoAccess",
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
				"parentName": "OperatorDemoAccessControlGroup",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcProduct",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcProduct_jrkjgfo",
					"labelPosition": "auto",
					"control": "$PDS_BtcProduct_jrkjgfo",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": []
				},
				"parentName": "GridContainerOperatorDemoAccess",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "addRecord_y113dwa",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_y113dwa_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcProduct",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UcdExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ExpansionPanel_j4eb0la_title)#",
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
					"visible": false,
					"alignItems": "stretch"
				},
				"parentName": "GeneralInfoTab",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "UcdToolsContainer",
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
				"parentName": "UcdExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UcdToolsFlexContainer",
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
				"parentName": "UcdToolsContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UcdRefreshButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_wqq7wqt_caption)#",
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
							"dataSourceName": "UcdListDS"
						}
					},
					"visible": true,
					"clickMode": "default"
				},
				"parentName": "UcdToolsFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UcdSettingsButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_gnf1gfx_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "UcdToolsFlexContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_54yo7ww",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_54yo7ww_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "UcdList"
						}
					}
				},
				"parentName": "UcdSettingsButton",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_xonsizs",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_xonsizs_caption)#",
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
				"parentName": "UcdSettingsButton",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "UcdSearchFilter",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(UcdSearchFilter_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"GridDetail_mutrpp6"
					]
				},
				"parentName": "UcdToolsFlexContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "UcdListContainer",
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
				"parentName": "UcdExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UcdList",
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
					"items": "$GridDetail_mutrpp6",
					"activeRow": "$GridDetail_mutrpp6_ActiveRow",
					"selectionState": "$GridDetail_mutrpp6_SelectionState",
					"primaryColumnName": "UcdListDS_Id",
					"columns": [
						{
							"id": "bfb98b41-a950-93b1-6a45-75895e4c5e3d",
							"code": "UcdListDS_BtcUcdNumber",
							"caption": "#ResourceString(UcdListDS_BtcUcdNumber)#",
							"dataValueType": 28
						},
						{
							"id": "c7b09539-8a5b-6a57-1cbe-f92e0319c869",
							"code": "UcdListDS_BtcUcdProductCode",
							"path": "BtcUcdProductCode",
							"caption": "#ResourceString(UcdListDS_BtcUcdProductCode)#",
							"dataValueType": 28
						},
						{
							"id": "48a918d0-439a-86f7-1403-40a06d9a20de",
							"code": "UcdListDS_BtcUcdProduct",
							"path": "BtcUcdProduct",
							"caption": "#ResourceString(UcdListDS_BtcUcdProduct)#",
							"dataValueType": 10,
							"referenceSchemaName": "Product"
						},
						{
							"id": "c53e45a4-2f52-e0bb-51c4-07e942fa3d89",
							"code": "UcdListDS_BtcUcdStartDate",
							"path": "BtcUcdStartDate",
							"caption": "#ResourceString(UcdListDS_BtcUcdStartDate)#",
							"dataValueType": 7
						}
					]
				},
				"parentName": "UcdListContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "MarketingCampaignGroup",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(MarketingCampaignGroup_title)#",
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
				"parentName": "GeneralInfoTab",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "GridContainer_3dujdiw",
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
				"parentName": "MarketingCampaignGroup",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainerMarketingCampaign",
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
				"parentName": "MarketingCampaignGroup",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcLeadCampaign",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcLeadCampaign_5f7oh9c",
					"labelPosition": "auto",
					"control": "$PDS_BtcLeadCampaign_5f7oh9c",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "addRecord_iph529g",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_iph529g_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcLeadCampaign",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcCampaniaEventId",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcCampaniaEventId_xhikr6c",
					"labelPosition": "auto",
					"control": "$PDS_BtcCampaniaEventId_xhikr6c",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "BtcCampaniyaType",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcCampaniyaType_vmhowog",
					"labelPosition": "auto",
					"control": "$PDS_BtcCampaniyaType_vmhowog",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "addRecord_s2d2i32",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_s2d2i32_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcCampaniyaType",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcMarketingEvent",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcMarketingEvent_bf8pt48",
					"labelPosition": "auto",
					"control": "$PDS_BtcMarketingEvent_bf8pt48",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "addRecord_ehwnn5y",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_ehwnn5y_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcMarketingEvent",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcCampaniyaSubtype",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcCampaniyaSubtype_nc7u6ju",
					"labelPosition": "auto",
					"control": "$PDS_BtcCampaniyaSubtype_nc7u6ju",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "addRecord_4k5pst3",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_4k5pst3_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcCampaniyaSubtype",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcEventDate",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.DateTimePicker",
					"pickerType": "date",
					"label": "$Resources.Strings.PDS_BtcEventDate_2hz05ej",
					"labelPosition": "auto",
					"control": "$PDS_BtcEventDate_2hz05ej",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "BtcMainProductCode",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 4,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcMainProductCode_v786lt2",
					"labelPosition": "auto",
					"control": "$PDS_BtcMainProductCode_v786lt2",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "BtcSiteId",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 4,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcSiteId_j4yysfl",
					"labelPosition": "auto",
					"control": "$PDS_BtcSiteId_j4yysfl",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "BtcLeadMainProduct",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 5,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcLeadMainProduct_mie24vp",
					"labelPosition": "auto",
					"control": "$PDS_BtcLeadMainProduct_mie24vp",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "insert",
				"name": "addRecord_qaksm9j",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_qaksm9j_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcLeadMainProduct",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BpmRef",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 5,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BpmRef_x71j6tk",
					"labelPosition": "auto",
					"control": "$PDS_BpmRef_x71j6tk",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 9
			},
			{
				"operation": "insert",
				"name": "BtcLeadMainProductType",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 6,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcLeadMainProductType_c8c131a",
					"labelPosition": "auto",
					"control": "$PDS_BtcLeadMainProductType_c8c131a",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 10
			},
			{
				"operation": "insert",
				"name": "addRecord_hasvuxd",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_hasvuxd_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcLeadMainProductType",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcPriority",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 6,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.PDS_BtcPriority_hwg644t",
					"labelPosition": "auto",
					"control": "$PDS_BtcPriority_hwg644t",
					"visible": false,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 11
			},
			{
				"operation": "insert",
				"name": "BtcProductVersionCode",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 7,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcProductVersionCode_tzoltkx",
					"labelPosition": "auto",
					"control": "$PDS_BtcProductVersionCode_tzoltkx",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 12
			},
			{
				"operation": "insert",
				"name": "BtcActivityPriority",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 7,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.PDS_BtcActivityPriority_e19ow7y",
					"labelPosition": "auto",
					"control": "$PDS_BtcActivityPriority_e19ow7y",
					"visible": false,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 13
			},
			{
				"operation": "insert",
				"name": "BtcProductVersion",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 8,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcProductVersion_jfa5ak1",
					"labelPosition": "auto",
					"control": "$PDS_BtcProductVersion_jfa5ak1",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 14
			},
			{
				"operation": "insert",
				"name": "addRecord_9df1fsf",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_9df1fsf_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcProductVersion",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcProductServiceLook",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 8,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcProductServiceLook_8kkd7z7",
					"labelPosition": "auto",
					"control": "$PDS_BtcProductServiceLook_8kkd7z7",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 15
			},
			{
				"operation": "insert",
				"name": "addRecord_g4z14i5",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_g4z14i5_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcProductServiceLook",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcLicenseInLead",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 9,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcLicenseInLead_58yh9k3",
					"labelPosition": "auto",
					"control": "$PDS_BtcLicenseInLead_58yh9k3",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"readonly": true
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 16
			},
			{
				"operation": "insert",
				"name": "addRecord_0i3kb0s",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_0i3kb0s_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcLicenseInLead",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcProductService",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 9,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcProductService_ikydg9v",
					"labelPosition": "auto",
					"control": "$PDS_BtcProductService_ikydg9v",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 17
			},
			{
				"operation": "insert",
				"name": "BtcProductCoefficient",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 10,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.PDS_BtcProductCoefficient_2e6ijhv",
					"labelPosition": "auto",
					"control": "$PDS_BtcProductCoefficient_2e6ijhv",
					"visible": false,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 18
			},
			{
				"operation": "insert",
				"name": "BtcProductServicePresentation",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 10,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcProductServicePresentation_s05pkhd",
					"labelPosition": "auto",
					"control": "$PDS_BtcProductServicePresentation_s05pkhd",
					"tooltip": "#ResourceString(BtcProductServicePresentation_tooltip)#",
					"readonly": true
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 19
			},
			{
				"operation": "insert",
				"name": "BtcJobCoefficient",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 11,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.PDS_BtcJobCoefficient_knpb2sb",
					"labelPosition": "auto",
					"control": "$PDS_BtcJobCoefficient_knpb2sb",
					"visible": false,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 20
			},
			{
				"operation": "insert",
				"name": "BtcEventCoefficient",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 11,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.PDS_BtcEventCoefficient_pgk7r3h",
					"labelPosition": "auto",
					"control": "$PDS_BtcEventCoefficient_pgk7r3h",
					"readonly": true,
					"visible": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainerMarketingCampaign",
				"propertyName": "items",
				"index": 21
			},
			{
				"operation": "insert",
				"name": "ExtendedLeadInfoExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ExpansionPanelExtendedLeadInfo_title)#",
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
				"parentName": "GeneralInfoTab",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "ExtendedLeadInfoToolsContainer",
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
				"parentName": "ExtendedLeadInfoExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ExtendedLeadInfoToolsFlexContainer",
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
				"parentName": "ExtendedLeadInfoToolsContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ExtendedLeadInfoRefreshButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_9mdvhf8_caption)#",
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
							"dataSourceName": "ExtendedLeadInfoListDS"
						}
					},
					"visible": true,
					"clickMode": "default"
				},
				"parentName": "ExtendedLeadInfoToolsFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ExtendedLeadInfoSettingsButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_or73hwl_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "ExtendedLeadInfoToolsFlexContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_bl6jns4",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_bl6jns4_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "ExtendedLeadInfoList"
						}
					}
				},
				"parentName": "ExtendedLeadInfoSettingsButton",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_0zpo1h5",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_0zpo1h5_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "LeadGenExtendedLeadInformation"
						}
					}
				},
				"parentName": "ExtendedLeadInfoSettingsButton",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ExtendedLeadInfoSearchFilter",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(ExtendedLeadInfoSearchFilter_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"ExtendedLeadInfoList"
					]
				},
				"parentName": "ExtendedLeadInfoToolsFlexContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "ExtendedLeadInfoListContainer",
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
				"parentName": "ExtendedLeadInfoExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ExtendedLeadInfoList",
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
					"items": "$ExtendedLeadInfoList",
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "ExtendedLeadInfoListDS_Id",
					"columns": [
						{
							"id": "ddd31c01-4a45-febe-d626-9d3003936372",
							"code": "ExtendedLeadInfoListDS_LeadGenLeadForms",
							"path": "LeadGenLeadForms",
							"caption": "#ResourceString(ExtendedLeadInfoListDS_LeadGenLeadForms)#",
							"dataValueType": 10,
							"referenceSchemaName": "LeadGenLeadForms"
						},
						{
							"id": "b2cfca8d-f5b5-2bef-5910-1bf364a561bb",
							"code": "ExtendedLeadInfoListDS_LeadGenCampaignGroups",
							"path": "LeadGenCampaignGroups",
							"caption": "#ResourceString(ExtendedLeadInfoListDS_LeadGenCampaignGroups)#",
							"dataValueType": 10,
							"referenceSchemaName": "LeadGenCampaignGroups"
						},
						{
							"id": "d2abec80-2745-bee2-1f78-d95e77354e39",
							"code": "ExtendedLeadInfoListDS_LeadGenCampaigns",
							"path": "LeadGenCampaigns",
							"caption": "#ResourceString(ExtendedLeadInfoListDS_LeadGenCampaigns)#",
							"dataValueType": 10,
							"referenceSchemaName": "LeadGenCampaigns"
						},
						{
							"id": "a7474687-f528-c019-f43f-c43ab0130179",
							"code": "ExtendedLeadInfoListDS_LeadGenAdSets",
							"path": "LeadGenAdSets",
							"caption": "#ResourceString(ExtendedLeadInfoListDS_LeadGenAdSets)#",
							"dataValueType": 10,
							"referenceSchemaName": "LeadGenAdSets"
						},
						{
							"id": "b7209ea0-fdcd-f486-43d4-b288fa702e66",
							"code": "ExtendedLeadInfoListDS_LeadGenAds",
							"path": "LeadGenAds",
							"caption": "#ResourceString(ExtendedLeadInfoListDS_LeadGenAds)#",
							"dataValueType": 10,
							"referenceSchemaName": "LeadGenAds"
						},
						{
							"id": "476bd8c7-9c96-bb70-8cf3-0e3ffb890338",
							"code": "ExtendedLeadInfoListDS_IsOrganicFacebook",
							"path": "IsOrganicFacebook",
							"caption": "#ResourceString(ExtendedLeadInfoListDS_IsOrganicFacebook)#",
							"dataValueType": 12
						},
						{
							"id": "897f7e6f-ce35-522b-d88b-f201c602aad3",
							"code": "ExtendedLeadInfoListDS_FacebookPlatform",
							"path": "FacebookPlatform",
							"caption": "#ResourceString(ExtendedLeadInfoListDS_FacebookPlatform)#",
							"dataValueType": 27
						}
					]
				},
				"parentName": "ExtendedLeadInfoListContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UCDTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(LicensesTAb_caption)#",
					"iconPosition": "only-text",
					"visible": true
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "UcdResubscriptionExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ExpansionPanel_rkssb8k_title)#",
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
				"parentName": "UCDTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UcdResubscriptionToolsContainer",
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
				"parentName": "UcdResubscriptionExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UcdResubscriptionToolsFlexContainer",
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
				"parentName": "UcdResubscriptionToolsContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UcdResubscriptionRefreshButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(UcdResubscriptionRefreshButton_caption)#",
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
							"dataSourceName": "UcdResubscriptionListDS"
						}
					},
					"visible": true,
					"clickMode": "default"
				},
				"parentName": "UcdResubscriptionToolsFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UcdResubscriptionSettingsButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_ddmzvju_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "UcdResubscriptionToolsFlexContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_6lo68gf",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_6lo68gf_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "UcdResubscriptionList"
						}
					}
				},
				"parentName": "UcdResubscriptionSettingsButton",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_e204a8s",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_e204a8s_caption)#",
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
				"parentName": "UcdResubscriptionSettingsButton",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "UcdResubscriptionSearchFilter",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(UcdResubscriptionSearchFilter_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"UcdResubscriptionList"
					]
				},
				"parentName": "UcdResubscriptionToolsFlexContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "UcdResubscriptionListContainer",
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
				"parentName": "UcdResubscriptionExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UcdResubscriptionList",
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
					"items": "$UcdResubscriptionList",
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "UcdResubscriptionListDS_Id",
					"columns": [
						{
							"id": "4ec615be-b24d-bc66-c5f5-ccd96a082bf7",
							"code": "UcdResubscriptionListDS_BtcUcdNumber",
							"caption": "#ResourceString(UcdResubscriptionListDS_BtcUcdNumber)#",
							"dataValueType": 28
						},
						{
							"id": "891091d3-8407-ef75-d7a9-18cc57a9329e",
							"code": "UcdResubscriptionListDS_BtcUcdProductCode",
							"path": "BtcUcdProductCode",
							"caption": "#ResourceString(UcdResubscriptionListDS_BtcUcdProductCode)#",
							"dataValueType": 28
						},
						{
							"id": "35305468-d56d-74c4-5ee5-a6169b8abf09",
							"code": "UcdResubscriptionListDS_BtcUcdProduct",
							"path": "BtcUcdProduct",
							"caption": "#ResourceString(UcdResubscriptionListDS_BtcUcdProduct)#",
							"dataValueType": 10,
							"referenceSchemaName": "Product"
						},
						{
							"id": "cb003e2b-d67e-81da-c83f-1236c0e0a68a",
							"code": "UcdResubscriptionListDS_BtcUcdStartDate",
							"path": "BtcUcdStartDate",
							"caption": "#ResourceString(UcdResubscriptionListDS_BtcUcdStartDate)#",
							"dataValueType": 7
						}
					],
					"referenceSchema": "BtcLicenses"
				},
				"parentName": "UcdResubscriptionListContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "LeadEngagementTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(LeadEngagementTab_caption)#",
					"iconPosition": "only-text"
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "SiteEventExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(SiteEventExpansionPanel_title)#",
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
				"parentName": "LeadEngagementTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "SiteEventToolsContainer",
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
				"parentName": "SiteEventExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "SiteEventToolsFlexContainer",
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
				"parentName": "SiteEventToolsContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "SiteEventRefreshButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_8o50o6v_caption)#",
					"icon": "reload-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.LoadDataRequest",
						"params": {
							"config": {
								"loadType": "reload"
							}
						}
					}
				},
				"parentName": "SiteEventToolsFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "SiteEventSettingsButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_pc9vgdn_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "SiteEventToolsFlexContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_kzmmgvd",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_kzmmgvd_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "SiteEventList"
						}
					}
				},
				"parentName": "SiteEventSettingsButton",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_k8u49an",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_k8u49an_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "SiteEvent"
						}
					}
				},
				"parentName": "SiteEventSettingsButton",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "SiteEventSearchFilter",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(SiteEventSearchFilter_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"GridDetail_zwmrmpd"
					]
				},
				"parentName": "SiteEventToolsFlexContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "SiteEventListContainer",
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
				"parentName": "SiteEventExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "SiteEventList",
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
					"items": "$GridDetail_zwmrmpd",
					"activeRow": "$GridDetail_zwmrmpd_ActiveRow",
					"selectionState": "$GridDetail_zwmrmpd_SelectionState",
					"primaryColumnName": "SiteEventListDS_Id",
					"columns": [
						{
							"id": "eee711e7-e6fd-c2ee-1629-9824dae4ee8b",
							"code": "SiteEventListDS_Source",
							"caption": "#ResourceString(SiteEventListDS_Source)#",
							"dataValueType": 28
						},
						{
							"id": "11318f68-55de-6497-6470-9126cd96783a",
							"code": "SiteEventListDS_SiteEventType",
							"path": "SiteEventType",
							"caption": "#ResourceString(SiteEventListDS_SiteEventType)#",
							"dataValueType": 10,
							"referenceSchemaName": "SiteEventType"
						}
					]
				},
				"parentName": "SiteEventListContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "LeadEngagementGridContainer",
				"values": {
					"type": "crt.GridContainer",
					"items": [],
					"rows": "minmax(32px, max-content)",
					"columns": [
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
				"parentName": "LeadEngagementTab",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "LeadEngagementGroup",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ExpansionPanel_hnhwn84_title)#",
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
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 2,
						"rowSpan": 1
					},
					"visible": true,
					"alignItems": "stretch"
				},
				"parentName": "LeadEngagementGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_22gxjue",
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
				"parentName": "LeadEngagementGroup",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "LeadEngagementGroupGridContainer",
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
				"parentName": "LeadEngagementGroup",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UtmCampaignStr",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_UtmCampaignStr_jf9a4dk",
					"labelPosition": "auto",
					"control": "$PDS_UtmCampaignStr_jf9a4dk",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "LeadEngagementGroupGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "LeadMedium",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_LeadMedium_froi0rn",
					"labelPosition": "auto",
					"control": "$PDS_LeadMedium_froi0rn",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "LeadEngagementGroupGridContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "addRecord_4uonvdt",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_4uonvdt_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "LeadMedium",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UtmMediumStr",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_UtmMediumStr_gitbhgv",
					"labelPosition": "auto",
					"control": "$PDS_UtmMediumStr_gitbhgv",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "LeadEngagementGroupGridContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "UtmContentStr",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_UtmContentStr_o0xodit",
					"labelPosition": "auto",
					"control": "$PDS_UtmContentStr_o0xodit",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "LeadEngagementGroupGridContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "UtmSourceStr",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_UtmSourceStr_e0qr5u8",
					"labelPosition": "auto",
					"control": "$PDS_UtmSourceStr_e0qr5u8",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "LeadEngagementGroupGridContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "UtmTermStr",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_UtmTermStr_3uygyos",
					"labelPosition": "auto",
					"control": "$PDS_UtmTermStr_3uygyos",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "LeadEngagementGroupGridContainer",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "BpmReference",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 4,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BpmRef_bnymnv4",
					"labelPosition": "auto",
					"control": "$PDS_BpmRef_bnymnv4",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "LeadEngagementGroupGridContainer",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "Event",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 5,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_Event_75v9e86",
					"labelPosition": "auto",
					"control": "$PDS_Event_75v9e86",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "LeadEngagementGroupGridContainer",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "addRecord_4y1m4ga",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_4y1m4ga_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "Event",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "HistoryTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(TabContainer_pgop1th_caption)#",
					"iconPosition": "only-text",
					"visible": true
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "OrdersExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ExpansionPanel_ptyxi9g_title)#",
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
				"parentName": "HistoryTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "OrdersToolsContainer",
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
				"parentName": "OrdersExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "OrdersToolsFlexContainer",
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
				"parentName": "OrdersToolsContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "OrdersAddButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailAddBtn_qaw57li_caption)#",
					"icon": "add-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.CreateRecordRequest"
					}
				},
				"parentName": "OrdersToolsFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "OrdersRefreshButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_xvce2n3_caption)#",
					"icon": "reload-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.LoadDataRequest",
						"params": {
							"config": {
								"loadType": "reload"
							}
						}
					}
				},
				"parentName": "OrdersToolsFlexContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "OrdersSettingsButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_670ayxg_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "OrdersToolsFlexContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_upu4g9i",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_upu4g9i_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "OrdersList"
						}
					}
				},
				"parentName": "OrdersSettingsButton",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_9qwodcg",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_9qwodcg_caption)#",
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
				"parentName": "OrdersSettingsButton",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "OrdersSearchFilter",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(OrdersSearchFilter_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"GridDetail_bh1xn9f"
					]
				},
				"parentName": "OrdersToolsFlexContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "OrdersListContainer",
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
					"items": "$GridDetail_bh1xn9f",
					"activeRow": "$GridDetail_bh1xn9f_ActiveRow",
					"selectionState": "$GridDetail_bh1xn9f_SelectionState",
					"primaryColumnName": "OrdersListDS_Id",
					"columns": [
						{
							"id": "2f0b1331-ae75-1ff0-96f9-c2875fd0399c",
							"code": "OrdersListDS_Number",
							"caption": "#ResourceString(OrdersListDS_Number)#",
							"dataValueType": 28
						},
						{
							"id": "2cb480b6-2e0b-9408-82e9-0c3b18688eeb",
							"code": "OrdersListDS_Account",
							"path": "Account",
							"caption": "#ResourceString(OrdersListDS_Account)#",
							"dataValueType": 10,
							"referenceSchemaName": "Account"
						},
						{
							"id": "5d3288bd-6d31-b334-072d-b767c9aaf4ed",
							"code": "OrdersListDS_Date",
							"path": "Date",
							"caption": "#ResourceString(OrdersListDS_Date)#",
							"dataValueType": 7
						},
						{
							"id": "71c2b723-7045-e167-e296-8bd05ce8f8c9",
							"code": "OrdersListDS_Owner",
							"path": "Owner",
							"caption": "#ResourceString(OrdersListDS_Owner)#",
							"dataValueType": 10,
							"referenceSchemaName": "Contact"
						}
					]
				},
				"parentName": "OrdersListContainer",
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
					"title": "#ResourceString(CallsExpansionPanel_title)#",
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
				"parentName": "HistoryTab",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "CallsToolsContainer",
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
				"parentName": "CallsToolsContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CallsRefreshButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_jxsisw0_caption)#",
					"icon": "reload-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.LoadDataRequest",
						"params": {
							"config": {
								"loadType": "reload"
							}
						}
					}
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
					"caption": "#ResourceString(GridDetailSettingsBtn_jqzq2tb_caption)#",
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
				"name": "GridDetailExportDataBtn_q7g8p4c",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_q7g8p4c_caption)#",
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
				"name": "GridDetailImportDataBtn_qlnjefq",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_qlnjefq_caption)#",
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
					"placeholder": "#ResourceString(CallsSearchFilter_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"GridDetail_njtkxc4"
					]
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
					},
					"alignItems": "stretch"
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
					"items": "$GridDetail_njtkxc4",
					"activeRow": "$GridDetail_njtkxc4_ActiveRow",
					"selectionState": "$GridDetail_njtkxc4_SelectionState",
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "CallsListDS_Id",
					"columns": [
						{
							"id": "584751e0-7e99-98ad-9111-c1c6c3a6cca1",
							"code": "CallsListDS_CreatedBy",
							"path": "CreatedBy",
							"caption": "#ResourceString(CallsListDS_CreatedBy)#",
							"dataValueType": 10,
							"referenceSchemaName": "Contact"
						},
						{
							"id": "f68a7654-1a67-0060-2add-2aa2ca6b86d8",
							"code": "CallsListDS_CreatedOn",
							"path": "CreatedOn",
							"caption": "#ResourceString(CallsListDS_CreatedOn)#",
							"dataValueType": 7
						},
						{
							"id": "92a33c62-b443-e29b-67c4-3a3aea8348c2",
							"code": "CallsListDS_Direction",
							"path": "Direction",
							"caption": "#ResourceString(CallsListDS_Direction)#",
							"dataValueType": 10,
							"referenceSchemaName": "CallDirection"
						},
						{
							"id": "e8e940e3-2cb3-bd23-dd5b-c649ae68176e",
							"code": "CallsListDS_CallerId",
							"path": "CallerId",
							"caption": "#ResourceString(CallsListDS_CallerId)#",
							"dataValueType": 28
						},
						{
							"id": "06cbda09-04d3-f1f0-1157-ccd3c655b1c4",
							"code": "CallsListDS_CalledId",
							"path": "CalledId",
							"caption": "#ResourceString(CallsListDS_CalledId)#",
							"dataValueType": 28
						},
						{
							"id": "683430ce-8786-8967-261a-df618aadef95",
							"code": "CallsListDS_Duration",
							"path": "Duration",
							"caption": "#ResourceString(CallsListDS_Duration)#",
							"dataValueType": 4
						},
						{
							"id": "4b527483-1319-e01d-d0a4-13510db42b63",
							"code": "CallsListDS_Contact",
							"path": "Contact",
							"caption": "#ResourceString(CallsListDS_Contact)#",
							"dataValueType": 10,
							"referenceSchemaName": "Contact"
						},
						{
							"id": "25611dd6-c391-3e6d-f291-84c8fec26ce3",
							"code": "CallsListDS_Account",
							"path": "Account",
							"caption": "#ResourceString(CallsListDS_Account)#",
							"dataValueType": 10,
							"referenceSchemaName": "Account"
						}
					]
				},
				"parentName": "CallsListContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ActivitiesExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ActivitiesExpansionPanel_title)#",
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
					"fitContent": true
				},
				"parentName": "HistoryTab",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "ActivitiesToolsContainer",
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
				"parentName": "ActivitiesExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ActivitiesToolsFlexContainer",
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
				"parentName": "ActivitiesToolsContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ActivitiesRefreshButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_xjs9smd_caption)#",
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
							"dataSourceName": "ActivitiesListDS"
						}
					}
				},
				"parentName": "ActivitiesToolsFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ActivitiesSettingsButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_neelcch_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "ActivitiesToolsFlexContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_3oh2ocn",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_3oh2ocn_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "ActivitiesList"
						}
					}
				},
				"parentName": "ActivitiesSettingsButton",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_0erd78m",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_0erd78m_caption)#",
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
				"parentName": "ActivitiesSettingsButton",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ActivitiesSearchFilter",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(ActivitiesSearchFilter_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"GridDetail_8p7n15r"
					]
				},
				"parentName": "ActivitiesToolsFlexContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "ActivitiesList_ArchivalQuickFilter",
				"values": {
					"type": "crt.QuickFilter",
					"config": {
						"caption": "#ResourceString(ActivitiesList_ArchivalQuickFilter_config_caption)#",
						"hint": "",
						"defaultValue": false,
						"approachState": false,
						"icon": "settings-button-icon",
						"iconPosition": "left-icon"
					},
					"_filterOptions": {
						"expose": [
							{
								"attribute": "ActivitiesList_ArchivalQuickFilter_GridDetail_8p7n15r",
								"converters": [
									{
										"converter": "crt.QuickFilterAttributeConverter",
										"args": [
											{
												"target": {
													"viewAttributeName": "GridDetail_8p7n15r",
													"customFilter": {
														"items": {
															"19a88b8e-d94b-41d7-8a92-5e1980d52d20": {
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
													},
													"dependencyFilters": null
												},
												"quickFilterType": "custom",
												"config": {
													"caption": "#ResourceString(ActivitiesList_ArchivalQuickFilter_config_caption)#",
													"defaultValue": false,
													"approachState": false
												}
											}
										]
									}
								]
							}
						],
						"from": [
							"ActivitiesList_ArchivalQuickFilter_Value"
						]
					},
					"filterType": "custom"
				},
				"parentName": "ActivitiesToolsFlexContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "ActivitiesListContainer",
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
					"items": "$GridDetail_8p7n15r",
					"activeRow": "$GridDetail_8p7n15r_ActiveRow",
					"selectionState": "$GridDetail_8p7n15r_SelectionState",
					"primaryColumnName": "ActivitiesListDS_Id",
					"columns": [
						{
							"id": "63f6ffbc-3d98-7429-23b7-e15f40529c6e",
							"code": "ActivitiesListDS_Title",
							"caption": "#ResourceString(ActivitiesListDS_Title)#",
							"dataValueType": 30
						},
						{
							"id": "1eed7ca3-964e-54d3-d9ed-b8b433ea3458",
							"code": "ActivitiesListDS_StartDate",
							"path": "StartDate",
							"caption": "#ResourceString(ActivitiesListDS_StartDate)#",
							"dataValueType": 7
						},
						{
							"id": "6771f385-7184-47c5-932b-e84e874eafde",
							"code": "ActivitiesListDS_Status",
							"path": "Status",
							"caption": "#ResourceString(ActivitiesListDS_Status)#",
							"dataValueType": 10,
							"referenceSchemaName": "ActivityStatus"
						}
					]
				},
				"parentName": "ActivitiesListContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "EmailsExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ExpansionPanel_hjzss71_title)#",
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
				"parentName": "HistoryTab",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "EmailsToolsContainer",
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
				"parentName": "EmailsExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "EmailsToolsFlexContainer",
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
				"parentName": "EmailsToolsContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "EmailsAddButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailAddBtn_9fr91hu_caption)#",
					"icon": "add-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.CreateRecordRequest"
					}
				},
				"parentName": "EmailsToolsFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "EmailsRefreshButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_bh7a9ex_caption)#",
					"icon": "reload-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.LoadDataRequest",
						"params": {
							"config": {
								"loadType": "reload"
							}
						}
					}
				},
				"parentName": "EmailsToolsFlexContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "EmailsSettingsButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_1v5h4ka_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "EmailsToolsFlexContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_x2yerjg",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_x2yerjg_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "EmailsList"
						}
					}
				},
				"parentName": "EmailsSettingsButton",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_ejui9u0",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_ejui9u0_caption)#",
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
				"parentName": "EmailsSettingsButton",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "EmailsSearchFilter",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(EmailsSearchFilter_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"GridDetail_y4api7f"
					]
				},
				"parentName": "EmailsToolsFlexContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "EmailsListContainer",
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
				"parentName": "EmailsExpansionPanel",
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
					"items": "$GridDetail_y4api7f",
					"activeRow": "$GridDetail_y4api7f_ActiveRow",
					"selectionState": "$GridDetail_y4api7f_SelectionState",
					"primaryColumnName": "EmailsListDS_Id",
					"columns": [
						{
							"id": "b209719e-92c5-3901-5875-64c862a5119a",
							"code": "EmailsListDS_Title",
							"caption": "#ResourceString(EmailsListDS_Title)#",
							"dataValueType": 30
						},
						{
							"id": "a5c90e43-6997-6655-775b-0b2dff18ae1d",
							"code": "EmailsListDS_Sender",
							"path": "Sender",
							"caption": "#ResourceString(EmailsListDS_Sender)#",
							"dataValueType": 28
						}
					]
				},
				"parentName": "EmailsListContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "StagesExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(StagesExpansionPanel_title)#",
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
					"fitContent": true
				},
				"parentName": "HistoryTab",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "StagesToolsContainer",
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
				"parentName": "StagesExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "StagesToolsFlexContainer",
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
				"parentName": "StagesToolsContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "StagesRefreshButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_txnen02_caption)#",
					"icon": "reload-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.LoadDataRequest",
						"params": {
							"config": {
								"loadType": "reload"
							}
						}
					}
				},
				"parentName": "StagesToolsFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "StagesSettingsButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_rqq6gia_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "StagesToolsFlexContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_tupkehx",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_tupkehx_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "StagesList"
						}
					}
				},
				"parentName": "StagesSettingsButton",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_07z0f0b",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_07z0f0b_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "LeadInQualifyStatus"
						}
					}
				},
				"parentName": "StagesSettingsButton",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "StagesSearchFilter",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(StagesSearchFilter_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"GridDetail_bzpt94k"
					]
				},
				"parentName": "StagesToolsFlexContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "StagesListContainer",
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
				"parentName": "StagesExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "StagesList",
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
					"items": "$GridDetail_bzpt94k",
					"activeRow": "$GridDetail_bzpt94k_ActiveRow",
					"selectionState": "$GridDetail_bzpt94k_SelectionState",
					"primaryColumnName": "StagesListDS_Id",
					"columns": [
						{
							"id": "e3be0ea3-8d28-7d02-8424-058f2f648bf7",
							"code": "StagesListDS_QualifyStatus",
							"path": "QualifyStatus",
							"caption": "#ResourceString(StagesListDS_QualifyStatus)#",
							"dataValueType": 10,
							"referenceSchemaName": "QualifyStatus"
						},
						{
							"id": "17bce3cd-63ff-6dd8-fdf9-95b12fa23393",
							"code": "StagesListDS_StartDate",
							"path": "StartDate",
							"caption": "#ResourceString(StagesListDS_StartDate)#",
							"dataValueType": 7
						},
						{
							"id": "8fe61407-fe2a-6b5f-c616-e4fe32e24fe9",
							"code": "StagesListDS_DueDate",
							"path": "DueDate",
							"caption": "#ResourceString(StagesListDS_DueDate)#",
							"dataValueType": 7
						}
					]
				},
				"parentName": "StagesListContainer",
				"propertyName": "items",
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
					"visible": false,
					"alignItems": "stretch"
				},
				"parentName": "HistoryTab",
				"propertyName": "items",
				"index": 5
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
					},
					"alignItems": "stretch"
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
					"caption": "#ResourceString(GridDetailAddBtn_w6rqt0c_caption)#",
					"icon": "add-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.CreateRecordRequest"
					}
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
					"caption": "#ResourceString(GridDetailRefreshBtn_nh6thts_caption)#",
					"icon": "reload-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.LoadDataRequest",
						"params": {
							"config": {
								"loadType": "reload"
							}
						}
					}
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
					"caption": "#ResourceString(GridDetailSettingsBtn_wadgn15_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "CasesToolsFlexContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_grxpz06",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_grxpz06_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "CasesList"
						}
					}
				},
				"parentName": "CasesSettingsButton",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_01izlm6",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_01izlm6_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "Case"
						}
					}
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
						"GridDetail_sxrjz1z"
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
					"items": "$GridDetail_sxrjz1z",
					"activeRow": "$GridDetail_sxrjz1z_ActiveRow",
					"selectionState": "$GridDetail_sxrjz1z_SelectionState",
					"primaryColumnName": "CasesListDS_Id",
					"columns": [
						{
							"id": "c1dcfccd-c6d3-fc5d-f291-5234ce9ef896",
							"code": "CasesListDS_Number",
							"caption": "#ResourceString(CasesListDS_Number)#",
							"dataValueType": 27
						},
						{
							"id": "a8ce62d5-c901-860c-161b-4c5e79b0a44f",
							"code": "CasesListDS_RegisteredOn",
							"path": "RegisteredOn",
							"caption": "#ResourceString(CasesListDS_RegisteredOn)#",
							"dataValueType": 7
						},
						{
							"id": "3d840812-fe8a-c076-7623-34b45d709bbc",
							"code": "CasesListDS_Subject",
							"path": "Subject",
							"caption": "#ResourceString(CasesListDS_Subject)#",
							"dataValueType": 30
						},
						{
							"id": "07456618-f077-e340-6155-bcd08b517b10",
							"code": "CasesListDS_Symptoms",
							"path": "Symptoms",
							"caption": "#ResourceString(CasesListDS_Symptoms)#",
							"dataValueType": 29
						}
					]
				},
				"parentName": "CasesListContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "TimelineTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(TabContainer_h0mauve_caption)#",
					"iconPosition": "only-text",
					"visible": true
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "GridContainerTimeline",
				"values": {
					"type": "crt.GridContainer",
					"items": [],
					"rows": "minmax(32px, max-content)",
					"columns": [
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
				"parentName": "TimelineTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "TimelineLead",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Timeline",
					"items": [],
					"tools": [],
					"hideTools": false,
					"masterSchemaId": "$Id",
					"caption": "#ResourceString(Timeline_3srpf4i_caption)#",
					"label": "#ResourceString(Timeline_3srpf4i_label)#",
					"filters": [],
					"masterEntitySchemaName": "Lead"
				},
				"parentName": "GridContainerTimeline",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Order_8jwx14k",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "BtcLead",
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
				"parentName": "TimelineLead",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Email_g14gnzy",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Lead",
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
				"parentName": "TimelineLead",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Activity_c1s0qj7",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Lead",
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
				"parentName": "TimelineLead",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Call_dm6xnzx",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Lead",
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
				"parentName": "TimelineLead",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "TimelineTile_OmniChat_5pc7ea0",
				"values": {
					"type": "crt.TimelineTile",
					"classes": [
						"view-element"
					],
					"linkedColumn": "Lead",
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
				"parentName": "TimelineLead",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "TimelineTile_SysFile_tedygfc",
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
				"parentName": "TimelineLead",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "TimelineTile_Feed_0ck4zmx",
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
				"parentName": "TimelineLead",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "MessageComposerSelector_cx8b0ew",
				"values": {
					"type": "crt.MessageComposerSelector",
					"items": [],
					"classes": [
						"view-element"
					]
				},
				"parentName": "TimelineLead",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "EmailComposer_ty98iqp",
				"values": {
					"type": "crt.EmailComposer",
					"classes": [
						"view-element"
					],
					"sortedByColumn": "CreatedOn",
					"data": {
						"uId": "b2326a5e-78a1-0a80-ab35-0e5da3292422",
						"schemaType": "Email",
						"sortedByColumn": "CreatedOn",
						"typeName": "crt.EmailComposer",
						"caption": "Email"
					},
					"recordId": "$Id",
					"defaultSenderRequest": "crt.DefaultSenderComposerRequest",
					"entitySchemaName": "Lead"
				},
				"parentName": "MessageComposerSelector_cx8b0ew",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FeedComposer_e6ek7nz",
				"values": {
					"type": "crt.FeedComposer",
					"classes": [
						"view-element"
					],
					"sortedByColumn": "CreatedOn",
					"data": {
						"uId": "8f5674a4-59f0-9576-62b4-eab6eacf043c",
						"schemaType": "Feed",
						"sortedByColumn": "CreatedOn",
						"typeName": "crt.FeedComposer",
						"caption": "Стрічка"
					},
					"feedType": "Record",
					"primaryColumnValue": "$Id",
					"cardState": "$CardState",
					"entitySchemaName": "Lead",
					"dataSourceName": "PDS"
				},
				"parentName": "MessageComposerSelector_cx8b0ew",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "TimelineFilter_Entity",
				"values": {
					"visible": true
				},
				"parentName": "TimelineLead",
				"propertyName": "filters",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "TimelineFilter_Date",
				"values": {
					"visible": true
				},
				"parentName": "TimelineLead",
				"propertyName": "filters",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "TimelineFilter_Owner",
				"values": {
					"visible": true
				},
				"parentName": "TimelineLead",
				"propertyName": "filters",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "TimelineFilter_SystemMessages",
				"values": {
					"visible": true
				},
				"parentName": "TimelineLead",
				"propertyName": "filters",
				"index": 3
			}
		]/**SCHEMA_VIEW_CONFIG_DIFF*/,
		viewModelConfigDiff: /**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"path": [
					"attributes"
				],
				"values": {
					"PDS_Owner_rz048li": {
						"modelConfig": {
							"path": "PDS.Owner"
						}
					},
					"Owner_Job": {
						"modelConfig": {
							"path": "PDS.Owner_Job"
						}
					},
					"PDS_BtcCorporateClient_9bc5qyc": {
						"modelConfig": {
							"path": "PDS.BtcCorporateClient"
						}
					},
					"PDS_Account_94ko1jw": {
						"modelConfig": {
							"path": "PDS.Account"
						}
					},
					"PDS_Contact_9yrap2o": {
						"modelConfig": {
							"path": "PDS.Contact"
						}
					},
					"PDS_BtcContragentPin_a7aheiy": {
						"modelConfig": {
							"path": "PDS.BtcContragentPin"
						}
					},
					"PDS_BtcBitrixId_q15zg87": {
						"modelConfig": {
							"path": "PDS.BtcBitrixId"
						}
					},
					"PDS_Email_f0e1hnk": {
						"modelConfig": {
							"path": "PDS.Email"
						}
					},
					"PDS_BtcContactNote_je8rnck": {
						"modelConfig": {
							"path": "PDS.BtcContactNote"
						}
					},
					"PDS_MobilePhone_og9g1j5": {
						"modelConfig": {
							"path": "PDS.MobilePhone"
						}
					},
					"PDS_Job_5j3x1af": {
						"modelConfig": {
							"path": "PDS.Job"
						}
					},
					"PDS_BtcJobTitle_60n26ep": {
						"modelConfig": {
							"path": "PDS.BtcJobTitle"
						}
					},
					"PDS_BtcJobId3_fyh2xxt": {
						"modelConfig": {
							"path": "PDS.BtcJobId3"
						}
					},
					"PDS_BtcIsArchival_v2ynxy3": {
						"modelConfig": {
							"path": "PDS.BtcIsArchival"
						}
					},
					"PDS_BtcProduct_jrkjgfo": {
						"modelConfig": {
							"path": "PDS.BtcProduct"
						}
					},
					"PDS_UtmCampaignStr_jf9a4dk": {
						"modelConfig": {
							"path": "PDS.UtmCampaignStr"
						}
					},
					"PDS_UtmMediumStr_gitbhgv": {
						"modelConfig": {
							"path": "PDS.UtmMediumStr"
						}
					},
					"PDS_UtmSourceStr_e0qr5u8": {
						"modelConfig": {
							"path": "PDS.UtmSourceStr"
						}
					},
					"PDS_LeadMedium_froi0rn": {
						"modelConfig": {
							"path": "PDS.LeadMedium"
						}
					},
					"PDS_UtmContentStr_o0xodit": {
						"modelConfig": {
							"path": "PDS.UtmContentStr"
						}
					},
					"PDS_UtmTermStr_3uygyos": {
						"modelConfig": {
							"path": "PDS.UtmTermStr"
						}
					},
					"PDS_BpmRef_bnymnv4": {
						"modelConfig": {
							"path": "PDS.BpmRef"
						}
					},
					"PDS_Event_75v9e86": {
						"modelConfig": {
							"path": "PDS.Event"
						}
					},
					"PDS_BtcCampaniaEventId_xhikr6c": {
						"modelConfig": {
							"path": "PDS.BtcCampaniaEventId"
						}
					},
					"PDS_BtcLeadCampaign_5f7oh9c": {
						"modelConfig": {
							"path": "PDS.BtcLeadCampaign"
						}
					},
					"PDS_BtcMarketingEvent_bf8pt48": {
						"modelConfig": {
							"path": "PDS.BtcMarketingEvent"
						}
					},
					"PDS_BtcCampaniyaType_vmhowog": {
						"modelConfig": {
							"path": "PDS.BtcCampaniyaType"
						}
					},
					"PDS_BtcEventDate_2hz05ej": {
						"modelConfig": {
							"path": "PDS.BtcEventDate"
						}
					},
					"PDS_BtcCampaniyaSubtype_nc7u6ju": {
						"modelConfig": {
							"path": "PDS.BtcCampaniyaSubtype"
						}
					},
					"PDS_BtcSiteId_j4yysfl": {
						"modelConfig": {
							"path": "PDS.BtcSiteId"
						}
					},
					"PDS_BtcMainProductCode_v786lt2": {
						"modelConfig": {
							"path": "PDS.BtcMainProductCode"
						}
					},
					"PDS_BpmRef_x71j6tk": {
						"modelConfig": {
							"path": "PDS.BpmRef"
						}
					},
					"PDS_BtcLeadMainProduct_mie24vp": {
						"modelConfig": {
							"path": "PDS.BtcLeadMainProduct"
						}
					},
					"PDS_BtcPriority_hwg644t": {
						"modelConfig": {
							"path": "PDS.BtcPriority"
						}
					},
					"PDS_BtcLeadMainProductType_c8c131a": {
						"modelConfig": {
							"path": "PDS.BtcLeadMainProductType"
						}
					},
					"PDS_BtcActivityPriority_e19ow7y": {
						"modelConfig": {
							"path": "PDS.BtcActivityPriority"
						}
					},
					"PDS_BtcProductCoefficient_zvpx3fd": {
						"modelConfig": {
							"path": "PDS.BtcProductCoefficient"
						}
					},
					"PDS_BtcProductVersionCode_tzoltkx": {
						"modelConfig": {
							"path": "PDS.BtcProductVersionCode"
						}
					},
					"PDS_BtcProductServiceLook_8kkd7z7": {
						"modelConfig": {
							"path": "PDS.BtcProductServiceLook"
						}
					},
					"PDS_BtcProductVersion_jfa5ak1": {
						"modelConfig": {
							"path": "PDS.BtcProductVersion"
						}
					},
					"PDS_BtcProductService_ikydg9v": {
						"modelConfig": {
							"path": "PDS.BtcProductService"
						}
					},
					"PDS_BtcLicenseInLead_58yh9k3": {
						"modelConfig": {
							"path": "PDS.BtcLicenseInLead"
						}
					},
					"PDS_BtcProductServicePresentation_s05pkhd": {
						"modelConfig": {
							"path": "PDS.BtcProductServicePresentation"
						}
					},
					"PDS_BtcProductCoefficient_2e6ijhv": {
						"modelConfig": {
							"path": "PDS.BtcProductCoefficient"
						}
					},
					"PDS_BtcEventCoefficient_pgk7r3h": {
						"modelConfig": {
							"path": "PDS.BtcEventCoefficient"
						}
					},
					"PDS_BtcJobCoefficient_knpb2sb": {
						"modelConfig": {
							"path": "PDS.BtcJobCoefficient"
						}
					},
					"ExtendedLeadInfoList": {
						"isCollection": true,
						"modelConfig": {
							"path": "ExtendedLeadInfoListDS",
							"sortingConfig": {
								"default": []
							}
						},
						"viewModelConfig": {
							"attributes": {
								"ExtendedLeadInfoListDS_LeadGenLeadForms": {
									"modelConfig": {
										"path": "ExtendedLeadInfoListDS.LeadGenLeadForms"
									}
								},
								"ExtendedLeadInfoListDS_LeadGenCampaignGroups": {
									"modelConfig": {
										"path": "ExtendedLeadInfoListDS.LeadGenCampaignGroups"
									}
								},
								"ExtendedLeadInfoListDS_LeadGenCampaigns": {
									"modelConfig": {
										"path": "ExtendedLeadInfoListDS.LeadGenCampaigns"
									}
								},
								"ExtendedLeadInfoListDS_LeadGenAdSets": {
									"modelConfig": {
										"path": "ExtendedLeadInfoListDS.LeadGenAdSets"
									}
								},
								"ExtendedLeadInfoListDS_LeadGenAds": {
									"modelConfig": {
										"path": "ExtendedLeadInfoListDS.LeadGenAds"
									}
								},
								"ExtendedLeadInfoListDS_IsOrganicFacebook": {
									"modelConfig": {
										"path": "ExtendedLeadInfoListDS.IsOrganicFacebook"
									}
								},
								"ExtendedLeadInfoListDS_FacebookPlatform": {
									"modelConfig": {
										"path": "ExtendedLeadInfoListDS.FacebookPlatform"
									}
								},
								"ExtendedLeadInfoListDS_Id": {
									"modelConfig": {
										"path": "ExtendedLeadInfoListDS.Id"
									}
								}
							}
						}
					},
					"UcdResubscriptionList": {
						"isCollection": true,
						"modelConfig": {
							"path": "UcdResubscriptionListDS"
						},
						"viewModelConfig": {
							"attributes": {
								"UcdResubscriptionListDS_BtcUcdNumber": {
									"modelConfig": {
										"path": "UcdResubscriptionListDS.BtcUcdNumber"
									}
								},
								"UcdResubscriptionListDS_BtcUcdProductCode": {
									"modelConfig": {
										"path": "UcdResubscriptionListDS.BtcUcdProductCode"
									}
								},
								"UcdResubscriptionListDS_BtcUcdProduct": {
									"modelConfig": {
										"path": "UcdResubscriptionListDS.BtcUcdProduct"
									}
								},
								"UcdResubscriptionListDS_BtcUcdStartDate": {
									"modelConfig": {
										"path": "UcdResubscriptionListDS.BtcUcdStartDate"
									}
								},
								"UcdResubscriptionListDS_Id": {
									"modelConfig": {
										"path": "UcdResubscriptionListDS.Id"
									}
								}
							}
						}
					},
					"PDS_LeadType_ru9vccd": {
						"modelConfig": {
							"path": "PDS.LeadType"
						}
					},
					"PDS_LeadDisqualifyReason_47k8t8z": {
						"modelConfig": {
							"path": "PDS.LeadDisqualifyReason"
						}
					},
					"PDS_CreatedOn_i072jmf": {
						"modelConfig": {
							"path": "PDS.CreatedOn"
						}
					},
					"PDS_QualifiedContact_lwemf86": {
						"modelConfig": {
							"path": "PDS.QualifiedContact"
						}
					},
					"PDS_QualifiedAccount_ptyev3x": {
						"modelConfig": {
							"path": "PDS.QualifiedAccount"
						}
					},
					"PageParameters_IsOwnerJobSalesManager": {
						"modelConfig": {
							"path": "PageParameters.IsOwnerJobSalesManager"
						}
					},
					"PDS_BtcString1_zrl25oo": {
						"modelConfig": {
							"path": "PDS.BtcString1"
						}
					},
					"PDS_BtcDebitOrder_0cnzrjl": {
						"modelConfig": {
							"path": "PDS.BtcDebitOrder"
						}
					},
					"GridDetail_mutrpp6": {
						"isCollection": true,
						"modelConfig": {
							"path": "UcdListDS",
							"sortingConfig": {
								"default": [
									{
										"direction": "desc",
										"columnName": "BtcUcdNumber"
									}
								]
							}
						},
						"viewModelConfig": {
							"attributes": {
								"UcdListDS_BtcUcdNumber": {
									"modelConfig": {
										"path": "UcdListDS.BtcUcdNumber"
									}
								},
								"UcdListDS_BtcUcdProductCode": {
									"modelConfig": {
										"path": "UcdListDS.BtcUcdProductCode"
									}
								},
								"UcdListDS_BtcUcdProduct": {
									"modelConfig": {
										"path": "UcdListDS.BtcUcdProduct"
									}
								},
								"UcdListDS_BtcUcdStartDate": {
									"modelConfig": {
										"path": "UcdListDS.BtcUcdStartDate"
									}
								},
								"UcdListDS_Id": {
									"modelConfig": {
										"path": "UcdListDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_zwmrmpd": {
						"isCollection": true,
						"modelConfig": {
							"path": "SiteEventListDS",
							"sortingConfig": {
								"default": []
							}
						},
						"viewModelConfig": {
							"attributes": {
								"SiteEventListDS_Source": {
									"modelConfig": {
										"path": "SiteEventListDS.Source"
									}
								},
								"SiteEventListDS_SiteEventType": {
									"modelConfig": {
										"path": "SiteEventListDS.SiteEventType"
									}
								},
								"SiteEventListDS_Id": {
									"modelConfig": {
										"path": "SiteEventListDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_bh1xn9f": {
						"isCollection": true,
						"modelConfig": {
							"path": "OrdersListDS"
						},
						"viewModelConfig": {
							"attributes": {
								"OrdersListDS_Number": {
									"modelConfig": {
										"path": "OrdersListDS.Number"
									}
								},
								"OrdersListDS_Account": {
									"modelConfig": {
										"path": "OrdersListDS.Account"
									}
								},
								"OrdersListDS_Date": {
									"modelConfig": {
										"path": "OrdersListDS.Date"
									}
								},
								"OrdersListDS_Owner": {
									"modelConfig": {
										"path": "OrdersListDS.Owner"
									}
								},
								"OrdersListDS_Id": {
									"modelConfig": {
										"path": "OrdersListDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_njtkxc4": {
						"isCollection": true,
						"modelConfig": {
							"path": "CallsListDS"
						},
						"viewModelConfig": {
							"attributes": {
								"CallsListDS_CreatedBy": {
									"modelConfig": {
										"path": "CallsListDS.CreatedBy"
									}
								},
								"CallsListDS_CreatedOn": {
									"modelConfig": {
										"path": "CallsListDS.CreatedOn"
									}
								},
								"CallsListDS_Direction": {
									"modelConfig": {
										"path": "CallsListDS.Direction"
									}
								},
								"CallsListDS_CallerId": {
									"modelConfig": {
										"path": "CallsListDS.CallerId"
									}
								},
								"CallsListDS_CalledId": {
									"modelConfig": {
										"path": "CallsListDS.CalledId"
									}
								},
								"CallsListDS_Duration": {
									"modelConfig": {
										"path": "CallsListDS.Duration"
									}
								},
								"CallsListDS_Contact": {
									"modelConfig": {
										"path": "CallsListDS.Contact"
									}
								},
								"CallsListDS_Account": {
									"modelConfig": {
										"path": "CallsListDS.Account"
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
					"GridDetail_8p7n15r": {
						"isCollection": true,
						"modelConfig": {
							"path": "ActivitiesListDS",
							"filterAttributes": [
								{
									"loadOnChange": true,
									"name": "GridDetail_8p7n15r_PredefinedFilter"
								},
								{
									"loadOnChange": true,
									"name": "ActivitiesList_Main_PredefinedFilter"
								},
								{
									"name": "ActivitiesList_ArchivalQuickFilter_GridDetail_8p7n15r",
									"loadOnChange": true
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"ActivitiesListDS_Title": {
									"modelConfig": {
										"path": "ActivitiesListDS.Title"
									}
								},
								"ActivitiesListDS_StartDate": {
									"modelConfig": {
										"path": "ActivitiesListDS.StartDate"
									}
								},
								"ActivitiesListDS_Status": {
									"modelConfig": {
										"path": "ActivitiesListDS.Status"
									}
								},
								"ActivitiesListDS_Id": {
									"modelConfig": {
										"path": "ActivitiesListDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_8p7n15r_PredefinedFilter": {
						"value": {
							"items": {
								"d4d3e899-ae0a-4e73-a329-619df98085bd": {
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
					"GridDetail_y4api7f": {
						"isCollection": true,
						"modelConfig": {
							"path": "EmailsListDS",
							"filterAttributes": [
								{
									"loadOnChange": true,
									"name": "GridDetail_y4api7f_PredefinedFilter"
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"EmailsListDS_Title": {
									"modelConfig": {
										"path": "EmailsListDS.Title"
									}
								},
								"EmailsListDS_Sender": {
									"modelConfig": {
										"path": "EmailsListDS.Sender"
									}
								},
								"EmailsListDS_Id": {
									"modelConfig": {
										"path": "EmailsListDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_y4api7f_PredefinedFilter": {
						"value": {
							"items": {
								"1b593dd5-5f1d-4301-9dbb-c70b36bfd426": {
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
								"1fb001c4-ba78-40a0-903e-d2162ff5afbd": {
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
					"GridDetail_bzpt94k": {
						"isCollection": true,
						"modelConfig": {
							"path": "StagesListDS",
							"filterAttributes": [
								{
									"loadOnChange": true,
									"name": "GridDetail_bzpt94k_PredefinedFilter"
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"StagesListDS_QualifyStatus": {
									"modelConfig": {
										"path": "StagesListDS.QualifyStatus"
									}
								},
								"StagesListDS_StartDate": {
									"modelConfig": {
										"path": "StagesListDS.StartDate"
									}
								},
								"StagesListDS_DueDate": {
									"modelConfig": {
										"path": "StagesListDS.DueDate"
									}
								},
								"StagesListDS_Id": {
									"modelConfig": {
										"path": "StagesListDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_bzpt94k_PredefinedFilter": {
						"value": {
							"items": {
								"0739c06e-dabb-419b-8edc-c0e6f0fe5a73": {
									"filterType": 1,
									"comparisonType": 3,
									"isEnabled": true,
									"trimDateTimeParameterToDate": false,
									"leftExpression": {
										"expressionType": 0,
										"columnPath": "QualifyStatus.IsDisplayed"
									},
									"isAggregative": false,
									"dataValueType": 12,
									"rightExpression": {
										"expressionType": 2,
										"parameter": {
											"dataValueType": 12,
											"value": true
										}
									}
								}
							},
							"logicalOperation": 0,
							"isEnabled": true,
							"filterType": 6,
							"rootSchemaName": "LeadInQualifyStatus"
						}
					},
					"GridDetail_sxrjz1z": {
						"isCollection": true,
						"modelConfig": {
							"path": "CasesListDS"
						},
						"viewModelConfig": {
							"attributes": {
								"CasesListDS_Number": {
									"modelConfig": {
										"path": "CasesListDS.Number"
									}
								},
								"CasesListDS_RegisteredOn": {
									"modelConfig": {
										"path": "CasesListDS.RegisteredOn"
									}
								},
								"CasesListDS_Subject": {
									"modelConfig": {
										"path": "CasesListDS.Subject"
									}
								},
								"CasesListDS_Symptoms": {
									"modelConfig": {
										"path": "CasesListDS.Symptoms"
									}
								},
								"CasesListDS_Id": {
									"modelConfig": {
										"path": "CasesListDS.Id"
									}
								}
							}
						}
					},
					"PageParameters_IsCurrentUserAdminOrAnalyst": {
						"modelConfig": {
							"path": "PageParameters.IsCurrentUserAdminOrAnalyst"
						}
					},
					"PageParameters_IsCurrentUserSalesDepartment": {
						"modelConfig": {
							"path": "PageParameters.IsCurrentUserSalesDepartment"
						}
					},
					"ActivitiesList_Main_PredefinedFilter": {
						"value": null
					}
				}
			}
		]/**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/,
		modelConfigDiff: /**SCHEMA_MODEL_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"path": [],
				"values": {
					"dependencies": {
						"ExtendedLeadInfoListDS": [
							{
								"attributePath": "LeadGenLeadForms",
								"relationPath": "PDS.Id"
							}
						],
						"UcdResubscriptionListDS": [
							{
								"attributePath": "BtcUcdContact",
								"relationPath": "PDS.QualifiedContact"
							}
						],
						"UcdListDS": [
							{
								"attributePath": "BtcLead",
								"relationPath": "PDS.Id"
							}
						],
						"OrdersListDS": [
							{
								"attributePath": "BtcLead",
								"relationPath": "PDS.Id"
							}
						],
						"CallsListDS": [
							{
								"attributePath": "Lead",
								"relationPath": "PDS.Id"
							}
						],
						"EmailsListDS": [
							{
								"attributePath": "Lead",
								"relationPath": "PDS.Id"
							}
						],
						"StagesListDS": [
							{
								"attributePath": "Lead",
								"relationPath": "PDS.Id"
							}
						],
						"CasesListDS": [
							{
								"attributePath": "BtcOrder",
								"relationPath": "PDS.BtcDebitOrder"
							}
						],
						"SiteEventListDS": [
							{
								"attributePath": "[Lead:BpmSessionId:BpmSessionId].Id",
								"relationPath": "PDS.Id"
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
					"ExtendedLeadInfoListDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "LeadGenExtendedLeadInformation",
							"attributes": {
								"LeadGenLeadForms": {
									"path": "LeadGenLeadForms"
								},
								"LeadGenCampaignGroups": {
									"path": "LeadGenCampaignGroups"
								},
								"LeadGenCampaigns": {
									"path": "LeadGenCampaigns"
								},
								"LeadGenAdSets": {
									"path": "LeadGenAdSets"
								},
								"LeadGenAds": {
									"path": "LeadGenAds"
								},
								"IsOrganicFacebook": {
									"path": "IsOrganicFacebook"
								},
								"FacebookPlatform": {
									"path": "FacebookPlatform"
								}
							}
						}
					},
					"UcdResubscriptionListDS": {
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
					"UcdListDS": {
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
					"SiteEventListDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "SiteEvent",
							"attributes": {
								"Source": {
									"path": "Source"
								},
								"SiteEventType": {
									"path": "SiteEventType"
								}
							}
						}
					},
					"OrdersListDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "Order",
							"attributes": {
								"Number": {
									"path": "Number"
								},
								"Account": {
									"path": "Account"
								},
								"Date": {
									"path": "Date"
								},
								"Owner": {
									"path": "Owner"
								}
							}
						}
					},
					"CallsListDS": {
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
								"Contact": {
									"path": "Contact"
								},
								"Account": {
									"path": "Account"
								}
							}
						}
					},
					"ActivitiesListDS": {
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
					"EmailsListDS": {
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
					},
					"StagesListDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "LeadInQualifyStatus",
							"attributes": {
								"QualifyStatus": {
									"path": "QualifyStatus"
								},
								"StartDate": {
									"path": "StartDate"
								},
								"DueDate": {
									"path": "DueDate"
								}
							}
						}
					},
					"CasesListDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "Case",
							"attributes": {
								"Number": {
									"path": "Number"
								},
								"RegisteredOn": {
									"path": "RegisteredOn"
								},
								"Subject": {
									"path": "Subject"
								},
								"Symptoms": {
									"path": "Symptoms"
								}
							}
						}
					}
				}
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
					"Owner_Job": {
						"path": "Owner.Job",
						"type": "ForwardReference"
					}
				}
			}
		]/**SCHEMA_MODEL_CONFIG_DIFF*/,
		handlers: /**SCHEMA_HANDLERS*/expertus.ui.pages.Leads_FormPage()/**SCHEMA_HANDLERS*/,
		converters: /**SCHEMA_CONVERTERS*/{}/**SCHEMA_CONVERTERS*/,
		validators: /**SCHEMA_VALIDATORS*/{}/**SCHEMA_VALIDATORS*/
	};
});