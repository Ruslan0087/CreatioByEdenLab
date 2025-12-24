define("EdlContactSearch_MiniPage", /**SCHEMA_DEPS*/["@expertus"]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/(expertus)/**SCHEMA_ARGS*/ {
	return {
		viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"name": "Main",
				"values": {
					"fitContent": true
				}
			},
			{
				"operation": "merge",
				"name": "SearchContainer",
				"values": {
					"layoutConfig": {}
				}
			},
			{
				"operation": "insert",
				"name": "ContactInfoExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ContactInfoExpansionPanel_title)#",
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
					"fitContent": true
				},
				"parentName": "Main",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ContactInfoGridContainer",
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
				"parentName": "ContactInfoExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GivenNameInput",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"label": "$Resources.Strings.GivenNameAttribute",
					"labelPosition": "above",
					"control": "$GivenNameAttribute"
				},
				"parentName": "ContactInfoGridContainer",
				"propertyName": "items"
			},
			{
				"operation": "insert",
				"name": "SurnameInput",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"label": "$Resources.Strings.SurnameAttribute",
					"labelPosition": "above",
					"control": "$SurnameAttribute"
				},
				"parentName": "ContactInfoGridContainer",
				"propertyName": "items"
			},
			{
				"operation": "insert",
				"name": "MiddleNameInput",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"label": "$Resources.Strings.MiddleNameAttribute",
					"labelPosition": "above",
					"control": "$MiddleNameAttribute"
				},
				"parentName": "ContactInfoGridContainer",
				"propertyName": "items"
			},
			{
				"operation": "insert",
				"name": "EmailInput",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.EmailInput",
					"label": "$Resources.Strings.EmailAttribute",
					"labelPosition": "above",
					"control": "$EmailAttribute"
				},
				"parentName": "ContactInfoGridContainer",
				"propertyName": "items"
			},
			{
				"operation": "insert",
				"name": "MobilePhoneInput",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.PhoneInput",
					"label": "$Resources.Strings.MobilePhoneAttribute",
					"labelPosition": "above",
					"control": "$MobilePhoneAttribute",
					"readonly": true
				},
				"parentName": "ContactInfoGridContainer",
				"propertyName": "items"
			},
			{
				"operation": "insert",
				"name": "AlternativeNumberGridContainer",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 3,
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
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"color": "primary",
					"borderRadius": "none",
					"visible": true,
					"alignItems": "stretch"
				},
				"parentName": "ContactInfoGridContainer",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "AlternativeNumberInput",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 7,
						"rowSpan": 1
					},
					"type": "crt.PhoneInput",
					"label": "$Resources.Strings.AlternativeNumberAttribute",
					"control": "$AlternativeNumberAttribute",
					"labelPosition": "above",
					"placeholder": "",
					"tooltip": "",
					"needHandleSave": false,
					"visible": true,
					"readonly": false
				},
				"parentName": "AlternativeNumberGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "AlternativeNumberFlexContainer",
				"values": {
					"layoutConfig": {
						"column": 8,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.FlexContainer",
					"direction": "row",
					"items": [],
					"fitContent": true,
					"visible": true,
					"color": "#2E502C00",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"alignItems": "stretch",
					"justifyContent": "center",
					"gap": "none",
					"wrap": "nowrap"
				},
				"parentName": "AlternativeNumberGridContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "FlexContainer_bd5h3l8",
				"values": {
					"type": "crt.FlexContainer",
					"direction": "row",
					"items": [],
					"fitContent": true
				},
				"parentName": "AlternativeNumberFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ApplyPhoneFilterButton",
				"values": {
					"type": "crt.Button",
					"color": "default",
					"disabled": false,
					"size": "large",
					"iconPosition": "only-icon",
					"menuItems": [],
					"clickMode": "default",
					"visible": true,
					"clicked": {
						"request": "edl.ApplyPhoneFilterRequest"
					},
					"icon": "message-composer-checkmark",
					"layoutConfig": {}
				},
				"parentName": "FlexContainer_bd5h3l8",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "merge",
				"name": "DataGridMain",
				"values": {
					"layoutConfig": {
						"styles": {
							"height": "min(calc(60vh - 184px), 800px)"
						},
					},
					"styles": {
						"height": "min(calc(60vh - 184px), 800px)"
					},
					"columns": [
						{
							"id": "e5fe8cf8-61fb-7dca-0bf0-c310c2150b35",
							"code": "MainDS_Surname",
							"path": "Surname",
							"caption": "#ResourceString(MainDS_Surname)#",
							"dataValueType": 28,
							"width": 189
						},
						{
							"id": "94cd8015-f19e-d0d5-d091-d67d94961cb0",
							"code": "MainDS_GivenName",
							"path": "GivenName",
							"caption": "#ResourceString(MainDS_GivenName)#",
							"dataValueType": 28,
							"width": 157
						},
						{
							"id": "786260fa-793c-c137-3010-99028e9edfeb",
							"code": "MainDS_MiddleName",
							"path": "MiddleName",
							"caption": "#ResourceString(MainDS_MiddleName)#",
							"dataValueType": 28,
							"width": 183
						},
						{
							"id": "f54071e2-c4a1-77e8-9a00-e8407976905c",
							"code": "MainDS_Email",
							"path": "Email",
							"caption": "#ResourceString(MainDS_Email)#",
							"dataValueType": 45,
							"width": 182
						},
						{
							"id": "85e50133-00a9-302b-7f7a-abe7fbcd5414",
							"code": "MainDS_MobilePhone",
							"path": "MobilePhone",
							"caption": "#ResourceString(MainDS_MobilePhone)#",
							"dataValueType": 42,
							"width": 190
						}
					]
				},
				"parentName": "DataGridMainContainer",
				"propertyName": "items"
			},
			{
				"operation": "remove",
				"name": "NewButton"
			},
			{
				"operation": "insert",
				"name": "NewNewButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(NewButton_caption)#",
					"color": "default",
					"disabled": false,
					"size": "large",
					"iconPosition": "left-icon",
					"icon": "add-button-icon",
					"clicked": {
						"request": "edl.CreateRecordRequest",
						"params": {
							"entityName": "Contact",
							"defaultValues": [
								{
									"attributeName": "Surname",
									"value": "$SurnameAttribute"
								},
								{
									"attributeName": "GivenName",
									"value": "$GivenNameAttribute"
								},
								{
									"attributeName": "MiddleName",
									"value": "$MiddleNameAttribute"
								},
								{
									"attributeName": "Email",
									"value": "$EmailAttribute"
								},
								{
									"attributeName": "MobilePhone",
									"value": "$MobilePhoneAttribute"
								},
								{
									"attributeName": "EdlIsMobilePhoneVerified",
									"value": true
								}
							]
						}
					},
					"clickMode": "default",
					"layoutConfig": {}
				},
				"parentName": "FooterLeftColumnContainer",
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
					"DataGridMain": {
						"isCollection": true,
						"modelConfig": {
							"path": "MainDS",
							"sortingConfig": {
								"default": [
									{
										"direction": "asc",
										"columnName": "GivenName"
									}
								]
							},
							"filterAttributes": [
								{
									"loadOnChange": true,
									"name": "DataGridMain_PredefinedFilter"
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"MainDS_Surname": {
									"modelConfig": {
										"path": "MainDS.Surname"
									}
								},
								"MainDS_GivenName": {
									"modelConfig": {
										"path": "MainDS.GivenName"
									}
								},
								"MainDS_MiddleName": {
									"modelConfig": {
										"path": "MainDS.MiddleName"
									}
								},
								"MainDS_Email": {
									"modelConfig": {
										"path": "MainDS.Email"
									}
								},
								"MainDS_MobilePhone": {
									"modelConfig": {
										"path": "MainDS.MobilePhone"
									}
								},
								"MainDS_Id": {
									"modelConfig": {
										"path": "MainDS.Id"
									}
								}
							}
						}
					},
					"SurnameAttribute": {
						"modelConfig": {
							"path": "PageParameters.Surname"
						}
					},
					"GivenNameAttribute": {
						"modelConfig": {
							"path": "PageParameters.GivenName"
						}
					},
					"MiddleNameAttribute": {
						"modelConfig": {
							"path": "PageParameters.MiddleName"
						}
					},
					"EmailAttribute": {
						"modelConfig": {
							"path": "PageParameters.Email"
						}
					},
					"MobilePhoneAttribute": {
						"modelConfig": {
							"path": "PageParameters.MobilePhone"
						}
					},
					"AlternativeNumberAttribute": {
						"modelConfig": {
							"path": "PageParameters.AlternativeNumber"
						}
					},
					"DataGridMain_PredefinedFilter": {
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
					"dataSources": {
						"MainDS": {
							"type": "crt.EntityDataSource",
							"scope": "viewElement",
							"config": {
								"entitySchemaName": "Contact",
								"attributes": {
									"Surname": {
										"path": "Surname"
									},
									"GivenName": {
										"path": "GivenName"
									},
									"MiddleName": {
										"path": "MiddleName"
									},
									"Email": {
										"path": "Email"
									},
									"MobilePhone": {
										"path": "MobilePhone"
									}
								}
							}
						}
					}
				}
			}
		]/**SCHEMA_MODEL_CONFIG_DIFF*/,
		handlers: /**SCHEMA_HANDLERS*/expertus.ui.pages.EdlContactSearch_MiniPage()/**SCHEMA_HANDLERS*/,
		converters: /**SCHEMA_CONVERTERS*/{}/**SCHEMA_CONVERTERS*/,
		validators: /**SCHEMA_VALIDATORS*/{}/**SCHEMA_VALIDATORS*/
	};
});