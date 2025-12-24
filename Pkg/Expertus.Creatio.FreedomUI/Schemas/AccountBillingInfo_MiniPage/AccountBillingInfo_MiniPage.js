define("AccountBillingInfo_MiniPage", /**SCHEMA_DEPS*/["@expertus"]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/(expertus)/**SCHEMA_ARGS*/ {
	return {
		viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"name": "MainContainer",
				"values": {
					"alignItems": "stretch"
				}
			},
			{
				"operation": "remove",
				"name": "Manager"
			},
			{
				"operation": "remove",
				"name": "addRecord_vhe9m1s"
			},
			{
				"operation": "merge",
				"name": "Country",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 6,
						"colSpan": 1,
						"rowSpan": 1
					}
				}
			},
			{
				"operation": "remove",
				"name": "ChiefAccountant"
			},
			{
				"operation": "remove",
				"name": "addRecord_zrfub3k"
			},
			{
				"operation": "merge",
				"name": "LegalEntity",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 8,
						"colSpan": 1,
						"rowSpan": 1
					}
				}
			},
			{
				"operation": "merge",
				"name": "BankingDetails",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 2
					}
				}
			},
			{
				"operation": "move",
				"name": "BankingDetails",
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "remove",
				"name": "Description"
			},
			{
				"operation": "insert",
				"name": "BtcAccountNumber",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.BtcAccountNumber",
					"labelPosition": "above",
					"control": "$BtcAccountNumber"
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "BtcBank",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.BtcBank",
					"labelPosition": "above",
					"control": "$BtcBank"
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "BtcBankLookup",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.AccountBillingInfoDS_BtcBankLookup_ngfdyzx",
					"labelPosition": "above",
					"control": "$AccountBillingInfoDS_BtcBankLookup_ngfdyzx",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List"
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "addRecord_jm9f6py",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_jm9f6py_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcBankLookup",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcMFO",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 4,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.BtcMFO",
					"labelPosition": "above",
					"control": "$BtcMFO"
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "BtcGuid1C",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 4,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.AccountBillingInfoDS_BtcGuid1C_dl2y49e",
					"labelPosition": "above",
					"control": "$AccountBillingInfoDS_BtcGuid1C_dl2y49e"
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "BtcTaxSystem",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 5,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.AccountBillingInfoDS_BtcTaxSystem_f6bgym3",
					"labelPosition": "above",
					"control": "$AccountBillingInfoDS_BtcTaxSystem_f6bgym3"
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "BtcCurrency",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 5,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.AccountBillingInfoDS_BtcCurrency_8948z2d",
					"labelPosition": "above",
					"control": "$AccountBillingInfoDS_BtcCurrency_8948z2d"
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "insert",
				"name": "GridContainer_5f7b3gf",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 6,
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
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 9
			},
			{
				"operation": "insert",
				"name": "EdlSignatory",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.AccountBillingInfoDS_EdlSignatory_mrbdoxu",
					"labelPosition": "above",
					"control": "$AccountBillingInfoDS_EdlSignatory_mrbdoxu",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": "#ResourceString(EdlSignatory_tooltip)#"
				},
				"parentName": "GridContainer_5f7b3gf",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "EdlPosition",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.AccountBillingInfoDS_EdlPosition_o30jzq7",
					"labelPosition": "above",
					"control": "$AccountBillingInfoDS_EdlPosition_o30jzq7",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": "#ResourceString(EdlPosition_tooltip)#"
				},
				"parentName": "GridContainer_5f7b3gf",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "BtcVOsobi",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 7,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.AccountBillingInfoDS_BtcVOsobi_8x6y9lj",
					"labelPosition": "above",
					"control": "$AccountBillingInfoDS_BtcVOsobi_8x6y9lj",
					"tooltip": "#ResourceString(BtcVOsobi_tooltip)#"
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 11
			},
			{
				"operation": "insert",
				"name": "BtcDieNaPidstavi",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 7,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": true,
					"label": "$Resources.Strings.AccountBillingInfoDS_BtcDieNaPidstavi_czc8zfr",
					"labelPosition": "above",
					"control": "$AccountBillingInfoDS_BtcDieNaPidstavi_czc8zfr",
					"tooltip": "#ResourceString(BtcDieNaPidstavi_tooltip)#"
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 12
			},
			{
				"operation": "insert",
				"name": "EdlIsMain",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 8,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.AccountBillingInfoDS_EdlIsMain_20icuba",
					"labelPosition": "above",
					"control": "$AccountBillingInfoDS_EdlIsMain_20icuba"
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 14
			},
			{
				"operation": "insert",
				"name": "AttachmentExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(AttachmentExpansionPanel_title)#",
					"toggleType": "material",
					"togglePosition": "before",
					"expanded": false,
					"labelColor": "auto",
					"fullWidthHeader": false,
					"titleWidth": "20",
					"padding": {
						"top": "small",
						"bottom": "small",
						"left": "none",
						"right": "none"
					},
					"fitContent": true,
					"visible": "$IsAttachmentPanelVisible",
					"alignItems": "stretch"
				},
				"parentName": "Main",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "AttachmentToolsGridContainer",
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
				"parentName": "AttachmentExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "AttachmentToolsFlexContainer",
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
				"parentName": "AttachmentToolsGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "AttachmentAddButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(AttachmentAddButton_caption)#",
					"icon": "upload-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {},
					"visible": true,
					"disabled": "$AttachmentListDisabled",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "AttachmentToolsFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "StampMenuItem",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(StampMenuItem_caption)#",
					"visible": true,
					"clicked": {
						"request": "crt.UploadFileRequest",
						"params": {
							"viewElementName": "AttachmentList",
							"tag": "account-billing-info-stamp",
							"allowedFileTypes": ".jpeg, .png"
						}
					},
					"icon": "box-icon"
				},
				"parentName": "AttachmentAddButton",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "SignatureMenuItem",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(SignatureMenuItem_caption)#",
					"visible": true,
					"clicked": {
						"request": "crt.UploadFileRequest",
						"params": {
							"viewElementName": "AttachmentList",
							"tag": "account-billing-info-signature",
							"allowedFileTypes": ".jpeg, .png"
						}
					},
					"icon": "pencil-button-icon"
				},
				"parentName": "AttachmentAddButton",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "AttachmentRefreshButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(AttachmentRefreshButton_caption)#",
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
							"dataSourceName": "AttachmentListDS"
						}
					}
				},
				"parentName": "AttachmentToolsFlexContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "AttachmentGridContainer",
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
				"parentName": "AttachmentExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "AttachmentList",
				"values": {
					"type": "crt.FileList",
					"masterRecordColumnValue": "$Id",
					"recordColumnName": "AccountBillingInfo",
					"layoutConfig": {
						"colSpan": 2,
						"column": 1,
						"row": 1,
						"rowSpan": 10
					},
					"items": "$AttachmentList",
					"primaryColumnName": "AttachmentListDS_Id",
					"columns": [
						{
							"id": "53a5f454-15bc-1d7b-deec-66e9185650fe",
							"code": "AttachmentListDS_Name",
							"caption": "#ResourceString(AttachmentListDS_Name)#",
							"dataValueType": 28
						},
						{
							"id": "545d1632-53a0-a1e7-6952-aef27a102d33",
							"code": "AttachmentListDS_CreatedOn",
							"caption": "#ResourceString(AttachmentListDS_CreatedOn)#",
							"dataValueType": 7
						},
						{
							"id": "0104eff3-ec40-0c20-b0ef-ef9f1ac0e829",
							"code": "AttachmentListDS_CreatedBy",
							"caption": "#ResourceString(AttachmentListDS_CreatedBy)#",
							"dataValueType": 10
						},
						{
							"id": "7c3ae2e7-1c19-f5a7-c0d1-823dffc7b1d2",
							"code": "AttachmentListDS_Size",
							"caption": "#ResourceString(AttachmentListDS_Size)#",
							"dataValueType": 4,
							"width": 146
						},
						{
							"id": "66274836-ffe8-4fd2-5c7b-ac9cb7ce265d",
							"code": "AttachmentListDS_Tag",
							"path": "Tag",
							"caption": "#ResourceString(AttachmentListDS_Tag)#",
							"dataValueType": 28,
							"width": 180
						}
					],
					"rowToolbarItems": [{
						"type": "crt.MenuItem",
						"caption": "DataGrid.RowToolbar.Delete",
						"icon": "delete-row-action",
						"disabled": "$AttachmentListDisabled",
						"clicked": {
							"request": "crt.DeleteRecordRequest",
							"params": {
								"itemsAttributeName": "AttachmentList",
								"recordId": "$AttachmentList.AttachmentListDS_Id"
							}
						}
					}],
					"visible": true,
					"droppable": false,
					"viewType": "list",
					"tileSize": "medium"
				},
				"parentName": "AttachmentGridContainer",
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
					"BtcAccountNumber": {
						"modelConfig": {
							"path": "AccountBillingInfoDS.BtcAccountNumber"
						}
					},
					"BtcBank": {
						"modelConfig": {
							"path": "AccountBillingInfoDS.BtcBank"
						}
					},
					"BtcMFO": {
						"modelConfig": {
							"path": "AccountBillingInfoDS.BtcMFO"
						}
					},
					"AccountBillingInfoDS_BtcTaxSystem_f6bgym3": {
						"modelConfig": {
							"path": "AccountBillingInfoDS.BtcTaxSystem"
						}
					},
					"AccountBillingInfoDS_EdlSignatory_mrbdoxu": {
						"modelConfig": {
							"path": "AccountBillingInfoDS.EdlSignatory"
						}
					},
					"AccountBillingInfoDS_EdlPosition_o30jzq7": {
						"modelConfig": {
							"path": "AccountBillingInfoDS.EdlPosition"
						}
					},
					"AccountBillingInfoDS_BtcBankLookup_ngfdyzx": {
						"modelConfig": {
							"path": "AccountBillingInfoDS.BtcBankLookup"
						}
					},
					"AccountBillingInfoDS_BtcGuid1C_dl2y49e": {
						"modelConfig": {
							"path": "AccountBillingInfoDS.BtcGuid1C"
						}
					},
					"AccountBillingInfoDS_BtcCurrency_8948z2d": {
						"modelConfig": {
							"path": "AccountBillingInfoDS.BtcCurrency"
						}
					},
					"AccountBillingInfoDS_EdlIsMain_20icuba": {
						"modelConfig": {
							"path": "AccountBillingInfoDS.EdlIsMain"
						}
					},
					"AccountBillingInfoDS_BtcVOsobi_8x6y9lj": {
						"modelConfig": {
							"path": "AccountBillingInfoDS.BtcVOsobi"
						}
					},
					"AccountBillingInfoDS_BtcDieNaPidstavi_czc8zfr": {
						"modelConfig": {
							"path": "AccountBillingInfoDS.BtcDieNaPidstavi"
						}
					},
					"AttachmentList": {
						"isCollection": true,
						"modelConfig": {
							"path": "AttachmentListDS",
							"sortingConfig": {
								"default": [
									{
										"columnName": "CreatedOn",
										"direction": "desc"
									}
								]
							}
						},
						"viewModelConfig": {
							"attributes": {
								"AttachmentListDS_Name": {
									"modelConfig": {
										"path": "AttachmentListDS.Name"
									}
								},
								"AttachmentListDS_CreatedOn": {
									"modelConfig": {
										"path": "AttachmentListDS.CreatedOn"
									}
								},
								"AttachmentListDS_CreatedBy": {
									"modelConfig": {
										"path": "AttachmentListDS.CreatedBy"
									}
								},
								"AttachmentListDS_Size": {
									"modelConfig": {
										"path": "AttachmentListDS.Size"
									}
								},
								"AttachmentListDS_Tag": {
									"modelConfig": {
										"path": "AttachmentListDS.Tag"
									}
								},
								"AttachmentListDS_Id": {
									"modelConfig": {
										"path": "AttachmentListDS.Id"
									}
								}
							}
						}
					},
					"Id": {
						"modelConfig": {
							"path": "AccountBillingInfoDS.Id"
						}
					},
					"AccountType": {
						"modelConfig": {
							"path": "AccountBillingInfoDS.AccountType"
						}
					},
					"IsAttachmentPanelVisible": {
						"value": false
					},
					"AttachmentListDisabled": {
						"value": false
					}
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
					"AttachmentListDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "AccountBillingInfoFile",
							"attributes": {
								"Name": {
									"path": "Name"
								},
								"CreatedOn": {
									"path": "CreatedOn"
								},
								"CreatedBy": {
									"path": "CreatedBy"
								},
								"Size": {
									"path": "Size"
								},
								"Tag": {
									"path": "Tag"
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
					"AccountBillingInfoDS",
					"config"
				],
				"values": {
					"entitySchemaName": "AccountBillingInfo",
					"attributes": {
						"AccountType": {
							"path": "Account.Type",
							"type": "ForwardReference"
						}
					}
				}
			}
		]/**SCHEMA_MODEL_CONFIG_DIFF*/,
		handlers: /**SCHEMA_HANDLERS*/expertus.ui.pages.AccountBillingInfo_MiniPage()/**SCHEMA_HANDLERS*/,
		converters: /**SCHEMA_CONVERTERS*/{}/**SCHEMA_CONVERTERS*/,
		validators: /**SCHEMA_VALIDATORS*/{}/**SCHEMA_VALIDATORS*/
	};
});