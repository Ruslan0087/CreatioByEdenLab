define("EdlMcferCampaign_FormPage", /**SCHEMA_DEPS*/["@expertus"]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/(expertus)/**SCHEMA_ARGS*/ {
	return {
		viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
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
				"operation": "remove",
				"name": "GeneralInfoTab"
			},
			{
				"operation": "remove",
				"name": "GeneralInfoTabContainer"
			},
			{
				"operation": "merge",
				"name": "CardToggleTabPanel",
				"values": {
					"styleType": "default",
					"bodyBackgroundColor": "primary-contrast-500",
					"selectedTabTitleColor": "auto",
					"tabTitleColor": "auto",
					"underlineSelectedTabColor": "auto",
					"headerBackgroundColor": "auto"
				}
			},
			{
				"operation": "merge",
				"name": "AttachmentList",
				"values": {
					"recordColumnName": "BtcMcferCampaign",
					"columns": [
						{
							"id": "3363c36a-cbdc-fb0a-7506-b3ae6498bc7f",
							"code": "AttachmentListDS_Name",
							"caption": "#ResourceString(AttachmentListDS_Name)#",
							"dataValueType": 28
						},
						{
							"id": "aedc201b-4338-9efd-8ada-d742db9b7df2",
							"code": "AttachmentListDS_CreatedOn",
							"caption": "#ResourceString(AttachmentListDS_CreatedOn)#",
							"dataValueType": 7
						},
						{
							"id": "2cf9b8b3-159a-e219-d757-4e5be3e07ac0",
							"code": "AttachmentListDS_CreatedBy",
							"caption": "#ResourceString(AttachmentListDS_CreatedBy)#",
							"dataValueType": 10
						},
						{
							"id": "50947d75-209c-894e-baa2-02e69a4cc110",
							"code": "AttachmentListDS_Size",
							"caption": "#ResourceString(AttachmentListDS_Size)#",
							"dataValueType": 4
						}
					],
					"visible": true
				}
			},
			{
				"operation": "insert",
				"name": "RunProcessButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(RunProcessButton_caption)#",
					"color": "default",
					"disabled": false,
					"size": "large",
					"iconPosition": "only-icon",
					"visible": true,
					"clicked": {},
					"clickMode": "menu",
					"icon": "process-button-icon",
					"menuItems": []
				},
				"parentName": "ActionButtonsContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "RemoveManagersButton",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(MenuItem_ih0rzlj_caption)#",
					"visible": true,
					"clicked": {
						"request": "crt.RunBusinessProcessRequest",
						"params": {
							"processName": "BtcProcess_cdb0041",
							"processRunType": "ForTheSelectedPage",
							"showNotification": true,
							"recordIdProcessParameterName": "Campania"
						}
					}
				},
				"parentName": "RunProcessButton",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_trercfa",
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
					"visible": true,
					"alignItems": "stretch"
				},
				"parentName": "CardContentContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "HeaderGridContainer",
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
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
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
				"parentName": "GridContainer_trercfa",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcName",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 4,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.BtcMcferCampaignDS_BtcName_rpywrz2",
					"labelPosition": "above",
					"control": "$BtcMcferCampaignDS_BtcName_rpywrz2"
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CreatedOn",
				"values": {
					"layoutConfig": {
						"column": 5,
						"row": 1,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.DateTimePicker",
					"pickerType": "datetime",
					"label": "$Resources.Strings.BtcMcferCampaignDS_CreatedOn_frp3glt",
					"labelPosition": "above",
					"control": "$BtcMcferCampaignDS_CreatedOn_frp3glt"
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "BtcCampaniaType",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.BtcMcferCampaignDS_BtcCampaniaType_yybbyth",
					"labelPosition": "above",
					"control": "$BtcMcferCampaignDS_BtcCampaniaType_yybbyth",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "addRecord_vzuk3ck",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcCampaniaType",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcStartHour",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.BtcMcferCampaignDS_BtcStartHour_72nphmk",
					"labelPosition": "above",
					"control": "$BtcMcferCampaignDS_BtcStartHour_72nphmk",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "BtcStartMinutes",
				"values": {
					"layoutConfig": {
						"column": 4,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.BtcMcferCampaignDS_BtcStartMinutes_owhtscl",
					"labelPosition": "above",
					"control": "$BtcMcferCampaignDS_BtcStartMinutes_owhtscl",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "BtcCampaniaStage",
				"values": {
					"layoutConfig": {
						"column": 5,
						"row": 2,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.BtcMcferCampaignDS_BtcCampaniaStage_kpvaej4",
					"labelPosition": "above",
					"control": "$BtcMcferCampaignDS_BtcCampaniaStage_kpvaej4",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "addRecord_ra4y5et",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcCampaniaStage",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcCampaniaType2",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.BtcMcferCampaignDS_BtcCampaniaType2_bo2puyy",
					"labelPosition": "above",
					"control": "$BtcMcferCampaignDS_BtcCampaniaType2_bo2puyy",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "addRecord_vibzp0m",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcCampaniaType2",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcFinishHour",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.BtcMcferCampaignDS_BtcFinishHour_aztqttu",
					"labelPosition": "above",
					"control": "$BtcMcferCampaignDS_BtcFinishHour_aztqttu",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "BtcFinishMinutes",
				"values": {
					"layoutConfig": {
						"column": 4,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.BtcMcferCampaignDS_BtcFinishMinutes_8sf6rc5",
					"labelPosition": "above",
					"control": "$BtcMcferCampaignDS_BtcFinishMinutes_8sf6rc5",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "insert",
				"name": "BtcPriority",
				"values": {
					"layoutConfig": {
						"column": 5,
						"row": 3,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.BtcMcferCampaignDS_BtcPriority_opjldba",
					"labelPosition": "above",
					"control": "$BtcMcferCampaignDS_BtcPriority_opjldba",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 9
			},
			{
				"operation": "insert",
				"name": "addRecord_ex1dpbx",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcPriority",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcCampaniaLifeTime",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 4,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.BtcMcferCampaignDS_BtcCampaniaLifeTime_k1i4f9o",
					"labelPosition": "above",
					"control": "$BtcMcferCampaignDS_BtcCampaniaLifeTime_k1i4f9o",
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 10
			},
			{
				"operation": "insert",
				"name": "BtcRingLifeTime",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 4,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.BtcMcferCampaignDS_BtcRingLifeTime_3jhb68g",
					"labelPosition": "above",
					"control": "$BtcMcferCampaignDS_BtcRingLifeTime_3jhb68g",
					"visible": false
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 11
			},
			{
				"operation": "insert",
				"name": "BtcCampaniaResponsible",
				"values": {
					"layoutConfig": {
						"column": 5,
						"row": 4,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.BtcMcferCampaignDS_BtcCampaniaResponsible_vx846do",
					"labelPosition": "above",
					"control": "$BtcMcferCampaignDS_BtcCampaniaResponsible_vx846do",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 12
			},
			{
				"operation": "insert",
				"name": "addRecord_zilvg5w",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcCampaniaResponsible",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcMaxNoCall",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 5,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.BtcMcferCampaignDS_BtcMaxNoCall_vk6tvxm",
					"labelPosition": "above",
					"control": "$BtcMcferCampaignDS_BtcMaxNoCall_vk6tvxm"
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 13
			},
			{
				"operation": "insert",
				"name": "BtcCampaniaDayLimit",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 5,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.BtcMcferCampaignDS_BtcCampaniaDayLimit_vxbqejq",
					"labelPosition": "above",
					"control": "$BtcMcferCampaignDS_BtcCampaniaDayLimit_vxbqejq",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 14
			},
			{
				"operation": "insert",
				"name": "BtcAllowDemo",
				"values": {
					"layoutConfig": {
						"column": 5,
						"row": 5,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.BtcMcferCampaignDS_BtcAllowDemo_z30mspt",
					"labelPosition": "right",
					"control": "$BtcMcferCampaignDS_BtcAllowDemo_z30mspt",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 15
			},
			{
				"operation": "insert",
				"name": "BtcMaxReapeatedCall",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 6,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.BtcMcferCampaignDS_BtcMaxReapeatedCall_jd8wz5v",
					"labelPosition": "above",
					"control": "$BtcMcferCampaignDS_BtcMaxReapeatedCall_jd8wz5v"
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 16
			},
			{
				"operation": "insert",
				"name": "BtcCloseLeadEndMonth",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 6,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.BtcMcferCampaignDS_BtcCloseLeadEndMonth_fdauy9i",
					"labelPosition": "right",
					"control": "$BtcMcferCampaignDS_BtcCloseLeadEndMonth_fdauy9i"
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 17
			},
			{
				"operation": "insert",
				"name": "BtcAllowGP",
				"values": {
					"layoutConfig": {
						"column": 5,
						"row": 6,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.BtcMcferCampaignDS_BtcAllowGP_hq1ew03",
					"labelPosition": "right",
					"control": "$BtcMcferCampaignDS_BtcAllowGP_hq1ew03",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 18
			},
			{
				"operation": "insert",
				"name": "BtcCampaniaDescription",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 7,
						"colSpan": 6,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": true,
					"label": "$Resources.Strings.BtcMcferCampaignDS_BtcCampaniaDescription_hbshht2",
					"labelPosition": "above",
					"control": "$BtcMcferCampaignDS_BtcCampaniaDescription_hbshht2",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 19
			},
			{
				"operation": "insert",
				"name": "LeadsTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(TabContainer_7gsm6q2_caption)#",
					"iconPosition": "only-text",
					"visible": true,
					"icon": null
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_4l38lqh",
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
				"parentName": "LeadsTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "LeadsExpansionPanel",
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
					"title": "#ResourceString(ExpansionPanel_s2oi41t_title)#",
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
				"parentName": "GridContainer_4l38lqh",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_ckpjrax",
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
				"parentName": "LeadsExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_eyxoj6e",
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
				"parentName": "GridContainer_ckpjrax",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_LeadsExpansionPanel",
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
				"parentName": "FlexContainer_eyxoj6e",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_LeadsExpansionPanel",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "LeadsList",
							"filters": "$GridDetail_a4lr5cg | crt.ToCollectionFilters : 'GridDetail_a4lr5cg' : $GridDetail_a4lr5cg_SelectionState"
						}
					},
					"visible": true
				},
				"parentName": "GridDetailSettingsBtn_LeadsExpansionPanel",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_LeadsExpansionPanel",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_caption)#",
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
				"parentName": "GridDetailSettingsBtn_LeadsExpansionPanel",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_LeadsExpansionPanel",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_placeholder)#",
					"iconOnly": true,
					"_filterOptions": {
						"expose": [
							{
								"attribute": "GridDetailSearchFilter_LeadsExpansionPanel_GridDetail_a4lr5cg",
								"converters": [
									{
										"converter": "crt.SearchFilterAttributeConverter",
										"args": [
											"GridDetail_a4lr5cg"
										]
									}
								]
							}
						],
						"from": [
							"GridDetailSearchFilter_LeadsExpansionPanel_SearchValue",
							"GridDetailSearchFilter_LeadsExpansionPanel_FilteredColumnsGroups"
						]
					}
				},
				"parentName": "FlexContainer_eyxoj6e",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridContainer_4cv2uv7",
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
				"parentName": "LeadsExpansionPanel",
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
					"items": "$GridDetail_a4lr5cg",
					"activeRow": "$GridDetail_a4lr5cg_ActiveRow",
					"selectionState": "$GridDetail_a4lr5cg_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_a4lr5cg_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_a4lr5cgDS_Id",
					"columns": [
						{
							"id": "f6c548df-7aa1-d578-8716-c9cc2c00d5c4",
							"code": "GridDetail_a4lr5cgDS_LeadName",
							"caption": "#ResourceString(GridDetail_a4lr5cgDS_LeadName)#",
							"dataValueType": 30,
							"width": 227.99998474121094
						},
						{
							"id": "f0d9ac76-39ed-b8cb-6e70-e65432d9ac36",
							"code": "GridDetail_a4lr5cgDS_Commentary",
							"path": "Commentary",
							"caption": "#ResourceString(GridDetail_a4lr5cgDS_Commentary)#",
							"dataValueType": 29
						},
						{
							"id": "58fb8f4a-b916-8675-6f7d-82aa53cbadfc",
							"code": "GridDetail_a4lr5cgDS_Account",
							"path": "Account",
							"caption": "#ResourceString(GridDetail_a4lr5cgDS_Account)#",
							"dataValueType": 28
						},
						{
							"id": "2e6181ed-eb6e-2bf6-1b46-d17679b15de3",
							"code": "GridDetail_a4lr5cgDS_BtcString1",
							"path": "BtcString1",
							"caption": "#ResourceString(GridDetail_a4lr5cgDS_BtcString1)#",
							"dataValueType": 28
						}
					],
					"placeholder": false,
					"bulkActions": []
				},
				"parentName": "GridContainer_4cv2uv7",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_a4lr5cg_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_a4lr5cg",
							"filters": "$GridDetail_a4lr5cg | crt.ToCollectionFilters : 'GridDetail_a4lr5cg' : $GridDetail_a4lr5cg_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_a4lr5cg_SelectionState"
						}
					}
				},
				"parentName": "LeadsList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_a4lr5cg_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_a4lr5cgDS",
							"filters": "$GridDetail_a4lr5cg | crt.ToCollectionFilters : 'GridDetail_a4lr5cg' : $GridDetail_a4lr5cg_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_a4lr5cg_SelectionState"
						}
					}
				},
				"parentName": "LeadsList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ActivityResultsTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(TabContainer_t2fo6nr_caption)#",
					"iconPosition": "only-text",
					"visible": true
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridContainer_yp58seh",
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
						"rowGap": 0
					}
				},
				"parentName": "ActivityResultsTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ActivitiesExpansionPanel",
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
					"title": "#ResourceString(ActivitiesExpansionPanel_title)#",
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
				"parentName": "GridContainer_yp58seh",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_rdqpeyd",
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
				"name": "FlexContainer_da9pv6g",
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
				"parentName": "GridContainer_rdqpeyd",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_ActivitiesExpansionPanel",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_caption)#",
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
							"dataSourceName": "GridDetail_a9j47brDS"
						}
					},
					"visible": true,
					"clickMode": "default"
				},
				"parentName": "FlexContainer_da9pv6g",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_ActivitiesExpansionPanel",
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
				"parentName": "FlexContainer_da9pv6g",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_ActivitiesExpansionPanel",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "ActivitiesList",
							"filters": "$GridDetail_a9j47br | crt.ToCollectionFilters : 'GridDetail_a9j47br' : $GridDetail_a9j47br_SelectionState"
						}
					},
					"visible": true
				},
				"parentName": "GridDetailSettingsBtn_ActivitiesExpansionPanel",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_ActivitiesExpansionPanel",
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
				"parentName": "GridDetailSettingsBtn_ActivitiesExpansionPanel",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_ActivitiesExpansionPanel",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_placeholder)#",
					"iconOnly": true,
					"_filterOptions": {
						"expose": [
							{
								"attribute": "GridDetailSearchFilter_ActivitiesExpansionPanel_GridDetail_a9j47br",
								"converters": [
									{
										"converter": "crt.SearchFilterAttributeConverter",
										"args": [
											"GridDetail_a9j47br"
										]
									}
								]
							}
						],
						"from": [
							"GridDetailSearchFilter_ActivitiesExpansionPanel_SearchValue",
							"GridDetailSearchFilter_ActivitiesExpansionPanel_FilteredColumnsGroups"
						]
					}
				},
				"parentName": "FlexContainer_da9pv6g",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "ArchivedActivitiesFilter",
				"values": {
					"type": "crt.QuickFilter",
					"config": {
						"caption": "#ResourceString(QuickFilter_eq2co6e_config_caption)#",
						"hint": "",
						"icon": "settings-button-icon",
						"iconPosition": "left-icon",
						"defaultValue": false,
						"approachState": false
					},
					"filterType": "custom",
					"_filterOptions": {
						"expose": [
							{
								"attribute": "ArchivedActivitiesFilter_GridDetail_a9j47br",
								"converters": [
									{
										"converter": "crt.QuickFilterAttributeConverter",
										"args": [
											{
												"target": {
													"viewAttributeName": "GridDetail_a9j47br",
													"customFilter": {
														"items": {
															"363b3581-bab8-48bf-95c6-7eef8825450b": {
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
													"caption": "#ResourceString(QuickFilter_eq2co6e_config_caption)#",
													"hint": "",
													"icon": "settings-button-icon",
													"iconPosition": "left-icon",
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
							"ArchivedActivitiesFilter_Value"
						]
					},
					"visible": true
				},
				"parentName": "FlexContainer_da9pv6g",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "GridContainer_aq9bez1",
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
							"selection": false
						},
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					},
					"items": "$GridDetail_a9j47br",
					"activeRow": "$GridDetail_a9j47br_ActiveRow",
					"selectionState": "$GridDetail_a9j47br_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_a9j47br_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_a9j47brDS_Id",
					"columns": [
						{
							"id": "9c968f8b-cc52-2c06-abcc-1a3767f44a4f",
							"code": "GridDetail_a9j47brDS_Title",
							"caption": "#ResourceString(GridDetail_a9j47brDS_Title)#",
							"dataValueType": 30
						},
						{
							"id": "cafc7186-e687-b2be-cd46-f676cb9ffee7",
							"code": "GridDetail_a9j47brDS_StartDate",
							"path": "StartDate",
							"caption": "#ResourceString(GridDetail_a9j47brDS_StartDate)#",
							"dataValueType": 7,
							"width": 259
						},
						{
							"id": "6ed94bb7-f226-0a18-6541-d5e39b9d97cc",
							"code": "GridDetail_a9j47brDS_DueDate",
							"path": "DueDate",
							"caption": "#ResourceString(GridDetail_a9j47brDS_DueDate)#",
							"dataValueType": 7
						},
						{
							"id": "d52df13b-ba43-1dbf-6ede-7529b4aeafbf",
							"code": "GridDetail_a9j47brDS_Priority",
							"path": "Priority",
							"caption": "#ResourceString(GridDetail_a9j47brDS_Priority)#",
							"dataValueType": 10,
							"referenceSchemaName": "ActivityPriority"
						}
					],
					"placeholder": false,
					"bulkActions": []
				},
				"parentName": "GridContainer_aq9bez1",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_a9j47br_AddTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Додати тег",
					"icon": "tag-icon",
					"clicked": {
						"request": "crt.AddTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_a9j47brDS",
							"filters": "$GridDetail_a9j47br | crt.ToCollectionFilters : 'GridDetail_a9j47br' : $GridDetail_a9j47br_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_a9j47br_SelectionState"
						}
					},
					"items": []
				},
				"parentName": "ActivitiesList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_a9j47br_RemoveTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити тег",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.RemoveTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_a9j47brDS",
							"filters": "$GridDetail_a9j47br | crt.ToCollectionFilters : 'GridDetail_a9j47br' : $GridDetail_a9j47br_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_a9j47br_SelectionState"
						}
					}
				},
				"parentName": "GridDetail_a9j47br_AddTagsBulkAction",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_a9j47br_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_a9j47br",
							"filters": "$GridDetail_a9j47br | crt.ToCollectionFilters : 'GridDetail_a9j47br' : $GridDetail_a9j47br_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_a9j47br_SelectionState"
						}
					}
				},
				"parentName": "ActivitiesList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetail_a9j47br_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_a9j47brDS",
							"filters": "$GridDetail_a9j47br | crt.ToCollectionFilters : 'GridDetail_a9j47br' : $GridDetail_a9j47br_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_a9j47br_SelectionState"
						}
					}
				},
				"parentName": "ActivitiesList",
				"propertyName": "bulkActions",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "ManagersTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(TabContainer_hnl0c4f_caption)#",
					"iconPosition": "only-text",
					"visible": true
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridContainer_6l2ardg",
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
						"rowGap": 0
					}
				},
				"parentName": "ManagersTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ManagersExpansionPanel",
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
					"title": "#ResourceString(ExpansionPanel_dachgvi_title)#",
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
				"parentName": "GridContainer_6l2ardg",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_6hixyh3",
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
				"parentName": "ManagersExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_fc7jjpu",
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
				"parentName": "GridContainer_6hixyh3",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailAddBtn_ManagersExpansionPanel",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailAddBtn_caption)#",
					"icon": "add-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.CreateRecordRequest",
						"params": {
							"entityName": "BtcManagersInCampania",
							"defaultValues": [
								{
									"attributeName": "BtcBtcMcferCampaign",
									"value": "$Id"
								}
							]
						}
					},
					"visible": true,
					"clickMode": "default"
				},
				"parentName": "FlexContainer_fc7jjpu",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_ManagersExpansionPanel",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_caption)#",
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
							"dataSourceName": "GridDetail_d81c42eDS"
						}
					},
					"visible": true,
					"clickMode": "default"
				},
				"parentName": "FlexContainer_fc7jjpu",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_ManagersExpansionPanel",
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
				"parentName": "FlexContainer_fc7jjpu",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_ManagersExpansionPanel",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "ManagersList",
							"filters": "$GridDetail_d81c42e | crt.ToCollectionFilters : 'GridDetail_d81c42e' : $GridDetail_d81c42e_SelectionState"
						}
					},
					"visible": true
				},
				"parentName": "GridDetailSettingsBtn_ManagersExpansionPanel",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_ManagersExpansionPanel",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "BtcManagersInCampania"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_ManagersExpansionPanel",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_ManagersExpansionPanel",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_placeholder)#",
					"iconOnly": true,
					"_filterOptions": {
						"expose": [
							{
								"attribute": "GridDetailSearchFilter_ManagersExpansionPanel_GridDetail_d81c42e",
								"converters": [
									{
										"converter": "crt.SearchFilterAttributeConverter",
										"args": [
											"GridDetail_d81c42e"
										]
									}
								]
							}
						],
						"from": [
							"GridDetailSearchFilter_ManagersExpansionPanel_SearchValue",
							"GridDetailSearchFilter_ManagersExpansionPanel_FilteredColumnsGroups"
						]
					}
				},
				"parentName": "FlexContainer_fc7jjpu",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "GridContainer_vdrxb7r",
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
				"parentName": "ManagersExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ManagersList",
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
					"items": "$GridDetail_d81c42e",
					"activeRow": "$GridDetail_d81c42e_ActiveRow",
					"selectionState": "$GridDetail_d81c42e_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_d81c42e_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_d81c42eDS_Id",
					"columns": [
						{
							"id": "67b9e751-91c6-19b4-daa9-414ac7f4b373",
							"code": "GridDetail_d81c42eDS_BtcManagerInCampania",
							"path": "BtcManagerInCampania",
							"caption": "#ResourceString(GridDetail_d81c42eDS_BtcManagerInCampania)#",
							"dataValueType": 10,
							"referenceSchemaName": "Contact"
						},
						{
							"id": "d937f0cb-146b-8177-4dd3-9108ad0f3662",
							"code": "GridDetail_d81c42eDS_BtcLimitInManager",
							"path": "BtcLimitInManager",
							"caption": "#ResourceString(GridDetail_d81c42eDS_BtcLimitInManager)#",
							"dataValueType": 4,
							"width": 179.99999237060547
						},
						{
							"id": "5e826cca-274c-d37b-c369-75d8c2a47cc3",
							"code": "GridDetail_d81c42eDS_BtcFactPutIntoWork",
							"path": "BtcFactPutIntoWork",
							"caption": "#ResourceString(GridDetail_d81c42eDS_BtcFactPutIntoWork)#",
							"dataValueType": 4,
							"width": 268.9971466064453
						},
						{
							"id": "8bc0382f-cfb5-8db2-38f2-4acecfcc39b7",
							"code": "GridDetail_d81c42eDS_BtcChimeCallPerDay",
							"path": "BtcChimeCallPerDay",
							"caption": "#ResourceString(GridDetail_d81c42eDS_BtcChimeCallPerDay)#",
							"dataValueType": 4,
							"width": 300.9985656738281
						},
						{
							"id": "8bcb4961-0138-787d-f715-73220ffb926f",
							"code": "GridDetail_d81c42eDS_BtcPrioritetInManager",
							"path": "BtcPrioritetInManager",
							"caption": "#ResourceString(GridDetail_d81c42eDS_BtcPrioritetInManager)#",
							"dataValueType": 10,
							"referenceSchemaName": "BtcBtcPriorityLook"
						}
					],
					"placeholder": false,
					"bulkActions": []
				},
				"parentName": "GridContainer_vdrxb7r",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_d81c42e_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_d81c42e",
							"filters": "$GridDetail_d81c42e | crt.ToCollectionFilters : 'GridDetail_d81c42e' : $GridDetail_d81c42e_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_d81c42e_SelectionState"
						}
					}
				},
				"parentName": "ManagersList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_d81c42e_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_d81c42eDS",
							"filters": "$GridDetail_d81c42e | crt.ToCollectionFilters : 'GridDetail_d81c42e' : $GridDetail_d81c42e_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_d81c42e_SelectionState"
						}
					}
				},
				"parentName": "ManagersList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ManagerGroupsTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(ManagerGroupsTab_caption)#",
					"iconPosition": "only-text"
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "GridContainer_aese8i3",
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
						"rowGap": 0
					}
				},
				"parentName": "ManagerGroupsTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ManagerGroupsExpansionPanel",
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
					"title": "#ResourceString(ManagerGroupsExpansionPanel_title)#",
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
				"parentName": "GridContainer_aese8i3",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_wiymbtm",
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
				"parentName": "ManagerGroupsExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_oj9ew5g",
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
				"parentName": "GridContainer_wiymbtm",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_ManagerGroupsExpansionPanel",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_caption)#",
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
							"dataSourceName": "GridDetail_9qo5t3aDS"
						}
					},
					"visible": true,
					"clickMode": "default"
				},
				"parentName": "FlexContainer_oj9ew5g",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_ManagerGroupsExpansionPanel",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": [],
					"visible": true
				},
				"parentName": "FlexContainer_oj9ew5g",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_ManagerGroupsExpansionPanel",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "ManagerGroupsList",
							"filters": "$GridDetail_9qo5t3a | crt.ToCollectionFilters : 'GridDetail_9qo5t3a' : $GridDetail_9qo5t3a_SelectionState"
						}
					},
					"visible": true
				},
				"parentName": "GridDetailSettingsBtn_ManagerGroupsExpansionPanel",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_ManagerGroupsExpansionPanel",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "BtcManagerGroupsInCampaniaDetail"
						}
					},
					"visible": true
				},
				"parentName": "GridDetailSettingsBtn_ManagerGroupsExpansionPanel",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_ManagerGroupsExpansionPanel",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_placeholder)#",
					"iconOnly": true,
					"_filterOptions": {
						"expose": [
							{
								"attribute": "GridDetailSearchFilter_ManagerGroupsExpansionPanel_GridDetail_9qo5t3a",
								"converters": [
									{
										"converter": "crt.SearchFilterAttributeConverter",
										"args": [
											"GridDetail_9qo5t3a"
										]
									}
								]
							}
						],
						"from": [
							"GridDetailSearchFilter_ManagerGroupsExpansionPanel_SearchValue",
							"GridDetailSearchFilter_ManagerGroupsExpansionPanel_FilteredColumnsGroups"
						]
					}
				},
				"parentName": "FlexContainer_oj9ew5g",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridContainer_t366mt2",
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
				"parentName": "ManagerGroupsExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ManagerGroupsList",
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
					"items": "$GridDetail_9qo5t3a",
					"activeRow": "$GridDetail_9qo5t3a_ActiveRow",
					"selectionState": "$GridDetail_9qo5t3a_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_9qo5t3a_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_9qo5t3aDS_Id",
					"columns": [
						{
							"id": "b60a0db4-78d0-8813-9ff5-47d29a704af3",
							"code": "GridDetail_9qo5t3aDS_BtcManagerGroup",
							"path": "BtcManagerGroup",
							"caption": "#ResourceString(GridDetail_9qo5t3aDS_BtcManagerGroup)#",
							"dataValueType": 10,
							"referenceSchemaName": "BtcUsersGroupLookup",
							"width": 500
						}
					],
					"placeholder": false,
					"bulkActions": []
				},
				"parentName": "GridContainer_t366mt2",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_9qo5t3a_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Export to Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_9qo5t3a",
							"filters": "$GridDetail_9qo5t3a | crt.ToCollectionFilters : 'GridDetail_9qo5t3a' : $GridDetail_9qo5t3a_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_9qo5t3a_SelectionState"
						}
					}
				},
				"parentName": "ManagerGroupsList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_9qo5t3a_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Delete",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_9qo5t3aDS",
							"filters": "$GridDetail_9qo5t3a | crt.ToCollectionFilters : 'GridDetail_9qo5t3a' : $GridDetail_9qo5t3a_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_9qo5t3a_SelectionState"
						}
					}
				},
				"parentName": "ManagerGroupsList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ProductsTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(ProductsTab_caption)#",
					"iconPosition": "only-text"
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "GridContainer_lhgnhu6",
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
						"rowGap": 0
					}
				},
				"parentName": "ProductsTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ProductsExpansionPanel",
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
					"title": "#ResourceString(ProductsExpansionPanel_title)#",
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
				"parentName": "GridContainer_lhgnhu6",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_1rul7cv",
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
				"parentName": "ProductsExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_keivrn9",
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
				"parentName": "GridContainer_1rul7cv",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_ProductsExpansionPanel",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_caption)#",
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
							"dataSourceName": "GridDetail_syzj1g9DS"
						}
					},
					"visible": true,
					"clickMode": "default"
				},
				"parentName": "FlexContainer_keivrn9",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_ProductsExpansionPanel",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": [],
					"visible": true
				},
				"parentName": "FlexContainer_keivrn9",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_ProductsExpansionPanel",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "ProductsList",
							"filters": "$GridDetail_syzj1g9 | crt.ToCollectionFilters : 'GridDetail_syzj1g9' : $GridDetail_syzj1g9_SelectionState"
						}
					},
					"visible": true
				},
				"parentName": "GridDetailSettingsBtn_ProductsExpansionPanel",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_ProductsExpansionPanel",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "BtcProductsInCampania"
						}
					},
					"visible": true
				},
				"parentName": "GridDetailSettingsBtn_ProductsExpansionPanel",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "SearchFilter_ProductsExpansionPanel",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_placeholder)#",
					"iconOnly": true,
					"_filterOptions": {
						"expose": [
							{
								"attribute": "SearchFilter_ProductsExpansionPanel_GridDetail_syzj1g9",
								"converters": [
									{
										"converter": "crt.SearchFilterAttributeConverter",
										"args": [
											"GridDetail_syzj1g9"
										]
									}
								]
							}
						],
						"from": [
							"SearchFilter_ProductsExpansionPanel_SearchValue",
							"SearchFilter_ProductsExpansionPanel_FilteredColumnsGroups"
						]
					}
				},
				"parentName": "FlexContainer_keivrn9",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridContainer_ravb6bd",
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
				"parentName": "ProductsExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ProductsList",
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
					"items": "$GridDetail_syzj1g9",
					"activeRow": "$GridDetail_syzj1g9_ActiveRow",
					"selectionState": "$GridDetail_syzj1g9_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_syzj1g9_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_syzj1g9DS_Id",
					"columns": [
						{
							"id": "012de9f5-d744-3a98-529d-8862e330b2d7",
							"code": "GridDetail_syzj1g9DS_BtcProduct",
							"path": "BtcProduct",
							"caption": "#ResourceString(GridDetail_syzj1g9DS_BtcProduct)#",
							"dataValueType": 10,
							"referenceSchemaName": "Product",
							"width": 559
						}
					],
					"placeholder": false,
					"bulkActions": []
				},
				"parentName": "GridContainer_ravb6bd",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_syzj1g9_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_syzj1g9",
							"filters": "$GridDetail_syzj1g9 | crt.ToCollectionFilters : 'GridDetail_syzj1g9' : $GridDetail_syzj1g9_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_syzj1g9_SelectionState"
						}
					}
				},
				"parentName": "ProductsList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_syzj1g9_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_syzj1g9DS",
							"filters": "$GridDetail_syzj1g9 | crt.ToCollectionFilters : 'GridDetail_syzj1g9' : $GridDetail_syzj1g9_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_syzj1g9_SelectionState"
						}
					}
				},
				"parentName": "ProductsList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "DecreeTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(DecreeTab_caption)#",
					"iconPosition": "only-text"
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "GridContainer_9nu69sx",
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
						"rowGap": 0
					}
				},
				"parentName": "DecreeTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "DecreesExpansionPanel",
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
					"title": "#ResourceString(ExpansionPanel_ms19tf1_title)#",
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
				"parentName": "GridContainer_9nu69sx",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_kpazza7",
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
				"parentName": "DecreesExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_9t5gb1o",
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
				"parentName": "GridContainer_kpazza7",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_DecreesExpansionPanel",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_caption)#",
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
							"dataSourceName": "GridDetail_gj8fqznDS"
						}
					},
					"visible": true,
					"clickMode": "default"
				},
				"parentName": "FlexContainer_9t5gb1o",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_DecreesExpansionPanel",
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
				"parentName": "FlexContainer_9t5gb1o",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_DecreesExpansionPanel",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "DecreesList",
							"filters": "$GridDetail_gj8fqzn | crt.ToCollectionFilters : 'GridDetail_gj8fqzn' : $GridDetail_gj8fqzn_SelectionState"
						}
					},
					"visible": true
				},
				"parentName": "GridDetailSettingsBtn_DecreesExpansionPanel",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_DecreessExpansionPanel",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "BtcPrescriptInCampania"
						}
					},
					"visible": true
				},
				"parentName": "GridDetailSettingsBtn_DecreesExpansionPanel",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "SearchFilter_DecreesExpansionPanel",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_placeholder)#",
					"iconOnly": true,
					"_filterOptions": {
						"expose": [
							{
								"attribute": "SearchFilter_DecreesExpansionPanel_GridDetail_gj8fqzn",
								"converters": [
									{
										"converter": "crt.SearchFilterAttributeConverter",
										"args": [
											"GridDetail_gj8fqzn"
										]
									}
								]
							}
						],
						"from": [
							"SearchFilter_DecreesExpansionPanel_SearchValue",
							"SearchFilter_DecreesExpansionPanel_FilteredColumnsGroups"
						]
					}
				},
				"parentName": "FlexContainer_9t5gb1o",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridContainer_fba5jnd",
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
				"parentName": "DecreesExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "DecreesList",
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
					"items": "$GridDetail_gj8fqzn",
					"activeRow": "$GridDetail_gj8fqzn_ActiveRow",
					"selectionState": "$GridDetail_gj8fqzn_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_gj8fqzn_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_gj8fqznDS_Id",
					"columns": [
						{
							"id": "7423e063-5fd3-2038-f0e7-ea41ec14de0b",
							"code": "GridDetail_gj8fqznDS_BtcPrescript",
							"path": "BtcPrescript",
							"caption": "#ResourceString(GridDetail_gj8fqznDS_BtcPrescript)#",
							"dataValueType": 10,
							"referenceSchemaName": "BtcPrescript",
							"width": 543
						}
					],
					"placeholder": false,
					"bulkActions": []
				},
				"parentName": "GridContainer_fba5jnd",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_gj8fqzn_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Export to Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_gj8fqzn",
							"filters": "$GridDetail_gj8fqzn | crt.ToCollectionFilters : 'GridDetail_gj8fqzn' : $GridDetail_gj8fqzn_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_gj8fqzn_SelectionState"
						}
					}
				},
				"parentName": "DecreesList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_gj8fqzn_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Delete",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_gj8fqznDS",
							"filters": "$GridDetail_gj8fqzn | crt.ToCollectionFilters : 'GridDetail_gj8fqzn' : $GridDetail_gj8fqzn_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_gj8fqzn_SelectionState"
						}
					}
				},
				"parentName": "DecreesList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "EventsTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(TabContainer_lx7p8jy_caption)#",
					"iconPosition": "only-text",
					"visible": true
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "GridContainer_2vtak32",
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
						"rowGap": 0
					}
				},
				"parentName": "EventsTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "EventsExpansionPanel",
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
					"title": "#ResourceString(ExpansionPanel_75xc592_title)#",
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
				"parentName": "GridContainer_2vtak32",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_zmgp8hd",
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
				"parentName": "EventsExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_vowf21s",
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
				"parentName": "GridContainer_zmgp8hd",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_EventsExpansionPanel",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": [],
					"visible": true
				},
				"parentName": "FlexContainer_vowf21s",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_EventsExpansionPanel",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "EventsList",
							"filters": "$GridDetail_zvs1189 | crt.ToCollectionFilters : 'GridDetail_zvs1189' : $GridDetail_zvs1189_SelectionState"
						}
					},
					"visible": true
				},
				"parentName": "GridDetailSettingsBtn_EventsExpansionPanel",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_EventsExpansionPanel",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "BtcCampaniaEventsDetail"
						}
					},
					"visible": true
				},
				"parentName": "GridDetailSettingsBtn_EventsExpansionPanel",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_t32riut",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_placeholder)#",
					"iconOnly": true,
					"_filterOptions": {
						"expose": [
							{
								"attribute": "GridDetailSearchFilter_t32riut_GridDetail_zvs1189",
								"converters": [
									{
										"converter": "crt.SearchFilterAttributeConverter",
										"args": [
											"GridDetail_zvs1189"
										]
									}
								]
							}
						],
						"from": [
							"GridDetailSearchFilter_t32riut_SearchValue",
							"GridDetailSearchFilter_t32riut_FilteredColumnsGroups"
						]
					}
				},
				"parentName": "FlexContainer_vowf21s",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridContainer_qlsidfp",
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
				"parentName": "EventsExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "EventsList",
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
							"selection": false
						}
					},
					"items": "$GridDetail_zvs1189",
					"activeRow": "$GridDetail_zvs1189_ActiveRow",
					"selectionState": "$GridDetail_zvs1189_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_zvs1189_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_zvs1189DS_Id",
					"columns": [
						{
							"id": "5a862258-d984-25f9-9047-1e4f740e2f77",
							"code": "GridDetail_zvs1189DS_BtcName",
							"caption": "#ResourceString(GridDetail_zvs1189DS_BtcName)#",
							"dataValueType": 28
						},
						{
							"id": "ae131df6-2c94-69c3-dfa5-5d2c12c6432a",
							"code": "GridDetail_zvs1189DS_BtcCampaniaEvent",
							"path": "BtcCampaniaEvent",
							"caption": "#ResourceString(GridDetail_zvs1189DS_BtcCampaniaEvent)#",
							"dataValueType": 10,
							"referenceSchemaName": "BtcCampaniaEventLook",
							"width": 381
						}
					],
					"placeholder": false,
					"bulkActions": []
				},
				"parentName": "GridContainer_qlsidfp",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_zvs1189_AddTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Додати тег",
					"icon": "tag-icon",
					"clicked": {
						"request": "crt.AddTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_zvs1189DS",
							"filters": "$GridDetail_zvs1189 | crt.ToCollectionFilters : 'GridDetail_zvs1189' : $GridDetail_zvs1189_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_zvs1189_SelectionState"
						}
					},
					"items": []
				},
				"parentName": "EventsList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_zvs1189_RemoveTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити тег",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.RemoveTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_zvs1189DS",
							"filters": "$GridDetail_zvs1189 | crt.ToCollectionFilters : 'GridDetail_zvs1189' : $GridDetail_zvs1189_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_zvs1189_SelectionState"
						}
					}
				},
				"parentName": "GridDetail_zvs1189_AddTagsBulkAction",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_zvs1189_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_zvs1189",
							"filters": "$GridDetail_zvs1189 | crt.ToCollectionFilters : 'GridDetail_zvs1189' : $GridDetail_zvs1189_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_zvs1189_SelectionState"
						}
					}
				},
				"parentName": "EventsList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetail_zvs1189_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_zvs1189DS",
							"filters": "$GridDetail_zvs1189 | crt.ToCollectionFilters : 'GridDetail_zvs1189' : $GridDetail_zvs1189_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_zvs1189_SelectionState"
						}
					}
				},
				"parentName": "EventsList",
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
					"BtcMcferCampaignDS_BtcName_rpywrz2": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.BtcName"
						}
					},
					"BtcMcferCampaignDS_CreatedOn_frp3glt": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.CreatedOn"
						}
					},
					"BtcMcferCampaignDS_BtcCampaniaStage_kpvaej4": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.BtcCampaniaStage"
						}
					},
					"BtcMcferCampaignDS_BtcPriority_opjldba": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.BtcPriority"
						}
					},
					"BtcMcferCampaignDS_BtcCampaniaResponsible_vx846do": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.BtcCampaniaResponsible"
						}
					},
					"BtcMcferCampaignDS_BtcCampaniaType_yybbyth": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.BtcCampaniaType"
						}
					},
					"BtcMcferCampaignDS_BtcCampaniaType2_bo2puyy": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.BtcCampaniaType2"
						}
					},
					"BtcMcferCampaignDS_BtcCampaniaLifeTime_k1i4f9o": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.BtcCampaniaLifeTime"
						}
					},
					"BtcMcferCampaignDS_BtcCloseLeadEndMonth_fdauy9i": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.BtcCloseLeadEndMonth"
						}
					},
					"BtcMcferCampaignDS_BtcMaxNoCall_vk6tvxm": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.BtcMaxNoCall"
						}
					},
					"BtcMcferCampaignDS_BtcMaxReapeatedCall_jd8wz5v": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.BtcMaxReapeatedCall"
						}
					},
					"BtcMcferCampaignDS_BtcAllowDemo_z30mspt": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.BtcAllowDemo"
						}
					},
					"BtcMcferCampaignDS_BtcAllowGP_hq1ew03": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.BtcAllowGP"
						}
					},
					"BtcMcferCampaignDS_BtcStartHour_72nphmk": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.BtcStartHour"
						},
						"validators": {
							"HoursValidator": {
								"type": "edl.HoursValidator",
								"params": {
									"message": "#ResourceString(InvalidHourFormat)#"
								}
							}
						}
					},
					"BtcMcferCampaignDS_BtcStartMinutes_owhtscl": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.BtcStartMinutes"
						},
						"validators": {
							"MinutesValidator": {
								"type": "edl.MinutesValidator",
								"params": {
									"message": "#ResourceString(InvalidMinuteFormat)#"
								}
							}
						}
					},
					"BtcMcferCampaignDS_BtcFinishHour_aztqttu": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.BtcFinishHour"
						},
						"validators": {
							"HoursValidator": {
								"type": "edl.HoursValidator",
								"params": {
									"message": "#ResourceString(InvalidHourFormat)#"
								}
							}
						}
					},
					"BtcMcferCampaignDS_BtcFinishMinutes_8sf6rc5": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.BtcFinishMinutes"
						},
						"validators": {
							"MinutesValidator": {
								"type": "edl.MinutesValidator",
								"params": {
									"message": "#ResourceString(InvalidMinuteFormat)#"
								}
							}
						}
					},
					"BtcMcferCampaignDS_BtcRingLifeTime_3jhb68g": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.BtcRingLifeTime"
						}
					},
					"BtcMcferCampaignDS_BtcCampaniaDayLimit_vxbqejq": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.BtcCampaniaDayLimit"
						}
					},
					"BtcMcferCampaignDS_BtcCampaniaDescription_hbshht2": {
						"modelConfig": {
							"path": "BtcMcferCampaignDS.BtcCampaniaDescription"
						}
					},
					"GridDetail_a4lr5cg": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_a4lr5cgDS",
							"filterAttributes": [
								{
									"name": "GridDetailSearchFilter_LeadsExpansionPanel_GridDetail_a4lr5cg",
									"loadOnChange": true
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_a4lr5cgDS_LeadName": {
									"modelConfig": {
										"path": "GridDetail_a4lr5cgDS.LeadName"
									}
								},
								"GridDetail_a4lr5cgDS_Commentary": {
									"modelConfig": {
										"path": "GridDetail_a4lr5cgDS.Commentary"
									}
								},
								"GridDetail_a4lr5cgDS_Account": {
									"modelConfig": {
										"path": "GridDetail_a4lr5cgDS.Account"
									}
								},
								"GridDetail_a4lr5cgDS_BtcString1": {
									"modelConfig": {
										"path": "GridDetail_a4lr5cgDS.BtcString1"
									}
								},
								"GridDetail_a4lr5cgDS_Id": {
									"modelConfig": {
										"path": "GridDetail_a4lr5cgDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_zvs1189": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_zvs1189DS",
							"filterAttributes": [
								{
									"loadOnChange": true,
									"name": "GridDetail_zvs1189_PredefinedFilter"
								},
								{
									"name": "GridDetailSearchFilter_t32riut_GridDetail_zvs1189",
									"loadOnChange": true
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_zvs1189DS_BtcName": {
									"modelConfig": {
										"path": "GridDetail_zvs1189DS.BtcName"
									}
								},
								"GridDetail_zvs1189DS_BtcCampaniaEvent": {
									"modelConfig": {
										"path": "GridDetail_zvs1189DS.BtcCampaniaEvent"
									}
								},
								"GridDetail_zvs1189DS_Id": {
									"modelConfig": {
										"path": "GridDetail_zvs1189DS.Id"
									}
								}
							}
						}
					},
					"GridDetail_zvs1189_PredefinedFilter": {
						"value": null
					},
					"GridDetail_a9j47br": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_a9j47brDS",
							"filterAttributes": [
								{
									"name": "ArchivedActivitiesFilter_GridDetail_a9j47br",
									"loadOnChange": true
								},
								{
									"name": "GridDetailSearchFilter_ActivitiesExpansionPanel_GridDetail_a9j47br",
									"loadOnChange": true
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_a9j47brDS_Title": {
									"modelConfig": {
										"path": "GridDetail_a9j47brDS.Title"
									}
								},
								"GridDetail_a9j47brDS_StartDate": {
									"modelConfig": {
										"path": "GridDetail_a9j47brDS.StartDate"
									}
								},
								"GridDetail_a9j47brDS_DueDate": {
									"modelConfig": {
										"path": "GridDetail_a9j47brDS.DueDate"
									}
								},
								"GridDetail_a9j47brDS_Priority": {
									"modelConfig": {
										"path": "GridDetail_a9j47brDS.Priority"
									}
								},
								"GridDetail_a9j47brDS_Id": {
									"modelConfig": {
										"path": "GridDetail_a9j47brDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_d81c42e": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_d81c42eDS",
							"filterAttributes": [
								{
									"name": "GridDetailSearchFilter_ManagersExpansionPanel_GridDetail_d81c42e",
									"loadOnChange": true
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_d81c42eDS_BtcManagerInCampania": {
									"modelConfig": {
										"path": "GridDetail_d81c42eDS.BtcManagerInCampania"
									}
								},
								"GridDetail_d81c42eDS_BtcLimitInManager": {
									"modelConfig": {
										"path": "GridDetail_d81c42eDS.BtcLimitInManager"
									}
								},
								"GridDetail_d81c42eDS_BtcFactPutIntoWork": {
									"modelConfig": {
										"path": "GridDetail_d81c42eDS.BtcFactPutIntoWork"
									}
								},
								"GridDetail_d81c42eDS_BtcChimeCallPerDay": {
									"modelConfig": {
										"path": "GridDetail_d81c42eDS.BtcChimeCallPerDay"
									}
								},
								"GridDetail_d81c42eDS_BtcPrioritetInManager": {
									"modelConfig": {
										"path": "GridDetail_d81c42eDS.BtcPrioritetInManager"
									}
								},
								"GridDetail_d81c42eDS_Id": {
									"modelConfig": {
										"path": "GridDetail_d81c42eDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_syzj1g9": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_syzj1g9DS",
							"sortingConfig": {
								"default": [
									{
										"direction": "asc",
										"columnName": "BtcProduct"
									}
								]
							},
							"filterAttributes": [
								{
									"name": "SearchFilter_ProductsExpansionPanel_GridDetail_syzj1g9",
									"loadOnChange": true
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_syzj1g9DS_BtcProduct": {
									"modelConfig": {
										"path": "GridDetail_syzj1g9DS.BtcProduct"
									}
								},
								"GridDetail_syzj1g9DS_Id": {
									"modelConfig": {
										"path": "GridDetail_syzj1g9DS.Id"
									}
								}
							}
						}
					},
					"GridDetail_gj8fqzn": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_gj8fqznDS",
							"filterAttributes": [
								{
									"name": "SearchFilter_DecreesExpansionPanel_GridDetail_gj8fqzn",
									"loadOnChange": true
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_gj8fqznDS_BtcPrescript": {
									"modelConfig": {
										"path": "GridDetail_gj8fqznDS.BtcPrescript"
									}
								},
								"GridDetail_gj8fqznDS_Id": {
									"modelConfig": {
										"path": "GridDetail_gj8fqznDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_9qo5t3a": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_9qo5t3aDS",
							"filterAttributes": [
								{
									"name": "GridDetailSearchFilter_ManagerGroupsExpansionPanel_GridDetail_9qo5t3a",
									"loadOnChange": true
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_9qo5t3aDS_BtcManagerGroup": {
									"modelConfig": {
										"path": "GridDetail_9qo5t3aDS.BtcManagerGroup"
									}
								},
								"GridDetail_9qo5t3aDS_Id": {
									"modelConfig": {
										"path": "GridDetail_9qo5t3aDS.Id"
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
					"primaryDataSourceName": "BtcMcferCampaignDS",
					"dependencies": {
						"GridDetail_a4lr5cgDS": [
							{
								"attributePath": "BtcLeadCampaign",
								"relationPath": "BtcMcferCampaignDS.Id"
							}
						],
						"GridDetail_zvs1189DS": [
							{
								"attributePath": "BtcBtcMcferCampaign",
								"relationPath": "BtcMcferCampaignDS.Id"
							}
						],
						"GridDetail_a9j47brDS": [
							{
								"attributePath": "BtcMcferCampaign",
								"relationPath": "BtcMcferCampaignDS.Id"
							}
						],
						"GridDetail_d81c42eDS": [
							{
								"attributePath": "BtcBtcMcferCampaign",
								"relationPath": "BtcMcferCampaignDS.Id"
							}
						],
						"GridDetail_syzj1g9DS": [
							{
								"attributePath": "BtcBtcMcferCampaign",
								"relationPath": "BtcMcferCampaignDS.Id"
							}
						],
						"GridDetail_gj8fqznDS": [
							{
								"attributePath": "BtcBtcMcferCampaign",
								"relationPath": "BtcMcferCampaignDS.Id"
							}
						],
						"GridDetail_9qo5t3aDS": [
							{
								"attributePath": "BtcBtcMcferCampaign",
								"relationPath": "BtcMcferCampaignDS.Id"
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
					"BtcMcferCampaignDS": {
						"type": "crt.EntityDataSource",
						"scope": "page",
						"config": {
							"entitySchemaName": "BtcMcferCampaign"
						}
					},
					"GridDetail_a4lr5cgDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "Lead",
							"attributes": {
								"LeadName": {
									"path": "LeadName"
								},
								"Commentary": {
									"path": "Commentary"
								},
								"Account": {
									"path": "Account"
								},
								"BtcString1": {
									"path": "BtcString1"
								}
							}
						}
					},
					"GridDetail_zvs1189DS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "BtcCampaniaEventsDetail",
							"attributes": {
								"BtcName": {
									"path": "BtcName"
								},
								"BtcCampaniaEvent": {
									"path": "BtcCampaniaEvent"
								}
							}
						}
					},
					"GridDetail_a9j47brDS": {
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
								"DueDate": {
									"path": "DueDate"
								},
								"Priority": {
									"path": "Priority"
								}
							}
						}
					},
					"GridDetail_d81c42eDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "BtcManagersInCampania",
							"attributes": {
								"BtcManagerInCampania": {
									"path": "BtcManagerInCampania"
								},
								"BtcLimitInManager": {
									"path": "BtcLimitInManager"
								},
								"BtcFactPutIntoWork": {
									"path": "BtcFactPutIntoWork"
								},
								"BtcChimeCallPerDay": {
									"path": "BtcChimeCallPerDay"
								},
								"BtcPrioritetInManager": {
									"path": "BtcPrioritetInManager"
								}
							}
						}
					},
					"GridDetail_syzj1g9DS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "BtcProductsInCampania",
							"attributes": {
								"BtcProduct": {
									"path": "BtcProduct"
								}
							}
						}
					},
					"GridDetail_gj8fqznDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "BtcPrescriptInCampania",
							"attributes": {
								"BtcPrescript": {
									"path": "BtcPrescript"
								}
							}
						}
					},
					"GridDetail_9qo5t3aDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "BtcManagerGroupsInCampaniaDetail",
							"attributes": {
								"BtcManagerGroup": {
									"path": "BtcManagerGroup"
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
					"AttachmentListDS",
					"config"
				],
				"values": {
					"entitySchemaName": "BtcMcferCampaignFile"
				}
			}
		]/**SCHEMA_MODEL_CONFIG_DIFF*/,
		handlers: /**SCHEMA_HANDLERS*/expertus.ui.pages.EdlMcferCampaign_FormPage()/**SCHEMA_HANDLERS*/,
		converters: /**SCHEMA_CONVERTERS*/{}/**SCHEMA_CONVERTERS*/,
		validators: /**SCHEMA_VALIDATORS*/expertus.ui.validators.EdlMcferCampaign_FormPage_Validators()/**SCHEMA_VALIDATORS*/
	};
});