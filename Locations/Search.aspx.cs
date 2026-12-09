using Kesco.Lib.BaseExtention;
using Kesco.Lib.BaseExtention.Enums.Controls;
using Kesco.Lib.DALC;
using Kesco.Lib.Entities;
using Kesco.Lib.Web.Controls.V4.Common;
using Kesco.Lib.Web.Controls.V4.TreeView;
using Kesco.Lib.Web.Settings;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Kesco.Lib.Web.Controls.V4;

namespace Kesco.App.Web.V4.Locations
{
	/// <summary>
	///     Класс формы Locations
	/// </summary>
	public partial class Locations : EntityPage
	{
		private Location _location;
		protected int LocationId;
		protected int SocketId;
		private int _loadById;


		/// <summary>
		///     Конструктор по умолчанию
		/// </summary>
		public Locations()
		{
			HelpUrl = "hlp/help.htm?id=1";
		}

		public override string HelpUrl { get; set; }

		/// <summary>
		///     Свойство указывающее, что у пользователя есть права на обновление
		/// </summary>
		public bool HasUpdate { get; set; }

		/// <summary>
		///     Событие пред-загрузки страницы
		/// </summary>
		/// <param name="sender">Объект страницы</param>
		/// <param name="e">Аргументы</param>
		protected void Page_PreInit(object sender, EventArgs e)
		{
			tvLocation.SetJsonData("LocationData.ashx");
			tvLocation.SetService("AddLocation", "EditLocation", "");

			tvLocation.DbSourceSettings = new TreeViewDbSourceSettings
			{
				TableName = "vwРасположения",
				ViewName = "vwРасположения",
				ConnectionString = Config.DS_user,
				PkField = "КодРасположения",
				NameField = "Расположение",
				PathField = "РасположениеPath1",
				RootName = Resx.GetString("Inv_lblLocations")
			};

			tvLocation.ColumnsType = new Dictionary<string, TypeCode>
			{
			{"WorkPlace", TypeCode.Int32}
			};

			tvLocation.OffTreeNodeFieldMap = new TreeViewOffCondition { ConditionType = TreeViewOffConditionTypeEnum.Int, FieldName1 = "Закрыто" };

			tvLocation.IsLoadData = true;
			tvLocation.LoadData = LoadTreeViewData;

			tvLocation.IsSaveState = true;
			tvLocation.ParamName = "InvLocTreeState";
			tvLocation.ClId = ClId;

			tvLocation.NodeName = Resx.GetString("Inv_lblLocation");

			tvLocation.ContextMenuAdd = true;
			tvLocation.ContextMenuRename = true;
			tvLocation.ContextMenuDelete = false;

			tvLocation.IsDeleteDefaultFilter = false;

			//tvLocation.DbSourceSettings.AddSqlParams = new Dictionary<string, object> { { "@Закрыто", "0" } };

			tvLocation.DbSourceSettings.AdditionalTable = new Dictionary<string, List<string>> { { "vwРозетки", new List<string> { "Розетка", "Примечание" } } };
			tvLocation.DbSourceSettings.FieldValuesList = new Dictionary<string, Dictionary<string, string>>
	    {
		{"WorkPlace",  new Dictionary<string, string>
				    {
					{ "1", Resx.GetString("ENUM_РабочееМесто_1") },
					{ "2", Resx.GetString("ENUM_РабочееМесто_2")  },
					{ "3", Resx.GetString("ENUM_РабочееМесто_3") },
					{ "4", Resx.GetString("ENUM_РабочееМесто_4") },
					{ "5", Resx.GetString("ENUM_РабочееМесто_5") }
				    }
		}
	    };

			tvLocation.ContextMenuCustomAdvancedActions = true;
			var serviceCustomClose = new List<string> { Resx.GetString("cmdClose") + "/" + Resx.GetString("cmdOpen"), "CloseLocation", "lock.gif" };
			tvLocation.SetServiceCustom(new List<List<string>> { serviceCustomClose });

			tvLocation.IsOrderMenu = false;
			tvLocation.IsSearchMenu = true;

			tvLocation.ShowFilterOptions = true;
			var listColumnAdvSearch = new List<string>
	    {
		"ParentId",
		"L",
		"R",
		"BitMask",
		"Office",
		"ЕстьДети",
		"ЕстьСотрудники",
		"ОрганизованыРабочиеМеста",
		"Изменил",
		"ЧасовойПояс",
		"Ключи",
		"Status"
	    };
			tvLocation.SetColumnAdvSearchName(listColumnAdvSearch);

			var listColumnNotNull = new List<string>
	    {
		"id",
		"text",
		"РасположениеPath1",
		"Сотрудник",
		"Изменено",
		"Status"
	    };
			tvLocation.SetColumnNotNullSearch(listColumnNotNull);

			var listColumnNotSplitWhenFilter = new List<string>
	    {
		"Сотрудник"
	    };
			tvLocation.SetColumnNotSplitWhenFilter(listColumnNotSplitWhenFilter);

			tvLocation.ColumnsHeaderAlias = new Dictionary<string, string>
	    {
		{"РасположениеPath1", Resx.GetString("Inv_lblLocationPath")},
		{"id", Resx.GetString("Inv_lblLocationCode")},
		{"text", Resx.GetString("Inv_lblLocation")},
		{"Сотрудник", Resx.GetString("lblChangedBy")},
		{"WorkPlace", Resx.GetString("Inv_lblWorkplace")},
		{"Изменено", Resx.GetString("lblChanged")},
		{"Закрыто", Resx.GetString("lblClosed")},
		{"Розетка", Resx.GetString("Inv_lblSocket")},
		{"Примечание", Resx.GetString("Inv_lblSocketNote")}
	    };
			tvLocation.ConditionName = Config.filterClause;

			tvLocation.ColumnsDefaultValues = new Dictionary<string, object>
	    {
		{"Закрыто", 0}
	    };

			tvLocation.Resizable = true;

			tvLocation.AddContentVisible = true;
			/*
			tvLocation.AdditionalContentText = "<div class=\"predicate_block\" style=\"margin-left:10px\">" +
							   "<div class=\"inline_predicate_block_text\">" +
							   "<input type=\"checkbox\" onclick=\"cmdasync('cmd','ShowCloseLocation', 'Status', this.checked);\"/>" +
							   "</div>" +
							   "<div class=\"inline_predicate_block_text\">" +
							   "&nbsp;показывать закрытые расположения" +
							   "</div></div>";
			*/
			ReturnId = string.IsNullOrEmpty(Request.QueryString["return"]) ? "" : Request.QueryString["return"];
			if (!ReturnId.IsNullEmptyOrZero())
			{
				if (Request.QueryString["socket"] == "1")
				{
					tvLocation.ReturnType = "socket";
					//JS.Write("tabActivate(1);");
				}
				tvLocation.ReturnCondition = string.IsNullOrEmpty(Request.QueryString["workplace"]) ? "" : Request.QueryString["workplace"];
			}

			if (!Request.QueryString["id"].IsNullEmptyOrZero())
				int.TryParse(Request.QueryString["id"], out _loadById);
			else if (!Request.QueryString["idloc"].IsNullEmptyOrZero())
				int.TryParse(Request.QueryString["idloc"], out _loadById);
			if (_loadById != 0)
			{
				if (Request.QueryString["socket"] == "1")
				{
					var sqlParams = new Dictionary<string, object> { { "@id", _loadById } };
					var dt = DBManager.GetData(SQLQueries.SELECT_РозеткаПоID, Config.DS_user, CommandType.Text, sqlParams);
					if (dt.Rows.Count > 0)
					{
						tvLocation.LoadById = Convert.ToInt32(dt.Rows[0]["КодРасположения"].ToString());
					}
				}
				else
					tvLocation.LoadById = _loadById;
			}

			GetPermissions();
			IsSilverLight = false;

		}

		/// <summary>
		///     Событие загрузки страницы
		/// </summary>
		/// <param name="sender">Объект страницы</param>
		/// <param name="e">Аргументы</param>
		protected void Page_Load(object sender, EventArgs e)
		{
			btnSocketAdd.OnClick = $"v4_grid.multiWinEditable('{gridSockets.ID}', '{gridSockets.GridCmdListnerIndex}', '{Guid.NewGuid()}',false,'{0}');";
			btnSocketAdd.Text = Resx.GetString("Inv_lblAddSocket");

			efTerritory.IsShowEditingStatus = false;

			JS.Write(@"socket_clientLocalization = {{
                socket_title:""{0}"",
                errOpenEditForm:""{1}""
            }};",
			    Resx.GetString("Inv_lblSocketEditing"),
			    Resx.GetString("TTN_errOpenEditForm")
			);

			if (!V4IsPostBack) SetMenuButtons();


			efTerritory.BeforeSearch += s => efTerritory.Filter.CodTTerritory.Value = "1,2,3,4,5";

			//IsRememberWindowProperties = true;
			//WindowParameters = new WindowParameters("InvLocSrchWndLeft", "InvLocSrchWndTop", "InvLocSrchWidth", "InvLocSrchHeight");
		}

		/// <summary>
		///     Проверка прав на таблицу
		/// </summary>
		/// <param name="sender">Объект страницы</param>
		/// <param name="e">Аргументы</param>
		protected void GetPermissions()
		{
			if (V4IsPostBack) return;

			var sqlParams = new Dictionary<string, object> { { "@TableName", "Инвентаризация.dbo.vwРасположения" } };
			var dt = DBManager.GetData(SQLQueries.SELECT_ПраваНаТаблицу, Config.DS_user, CommandType.Text, sqlParams);

			if (dt.Rows.Count > 0)
			{
				//HasSelect = Convert.ToBoolean(dt.Rows[0]["PermOnSelect"]);
				//HasInsert = Convert.ToBoolean(dt.Rows[0]["PermOnInsert"]);
				HasUpdate = Convert.ToBoolean(dt.Rows[0]["PermOnUpdate"]);
				//HasDelete = Convert.ToBoolean(dt.Rows[0]["PermOnDelete"]);
			}

		}

		protected void Page_LoadComplete(object sender, EventArgs e)
		{
		}

		protected void Page_PreRender(object sender, EventArgs e)
		{
		}

		protected void Page_UnLoad(object sender, EventArgs e)
		{
			if (_loadById != 0)
			{
				JS.Write("$('#{0}_anchor').focus();", _loadById);
			}
		}

		/// <summary>
		///     Загрузка данных в соответствии с выбранным значением в дереве
		/// </summary>
		/// <param name="id">Идентификатор выбранного значения в дереве</param>
		private void LoadTreeViewData(string id)
		{
			LoadDataLocation(int.Parse(id));
			JS.Write("v4_grid.recordsCloseAll('{0}', null);", gridSockets.ID);
			RestoreCursor();
		}

		/// <summary>
		///     Обработка клиентских команд
		/// </summary>
		/// <param name="cmd">Команды</param>
		/// <param name="param">Параметры</param>
		protected override void ProcessCommand(string cmd, NameValueCollection param)
		{
			switch (cmd)
			{

				case "LoadTreeViewData":
					LoadDataLocation(int.Parse(param["Id"]));
					RestoreCursor();
					break;
				case "SocketSave":
					SetSocketGridDataSource();
					JS.Write(gridSockets.GеtRowCount() == 0 ? "$('#btnSocketAdd').show();" : "$('#btnSocketAdd').hide();");
					break;
				case "SocketRefresh":
					SetSocketGridDataSource();
					break;
				case "SocketAndNetRefresh":
					SetEqupmentGridDataSource();
					SetSocketGridDataSource();
					SetNetGridDataSource();
					break;
				case "SocketDelete":
					if (!param["SocketId"].IsNullEmptyOrZero())
					{
						var socketId = Convert.ToInt32(param["SocketId"]);
						DBManager.ExecuteNonQuery(SQLQueries.DELETE_ID_Розетки, socketId, CommandType.Text,
						    Config.DS_user);
						LoadDataLocation(Convert.ToInt32(_location.Id));
					}

					break;
				case "LocationRefresh":
					var isNew = param["IsNew"];

					JS.Write("location_Records_Close();");
					JS.Write("v4_reloadNode('tvLocation', '{0}');", LocationId);

					break;
				case "RenderUserCount":
					LoadUserCount(int.Parse(param["Id"]));
					break;
				case "AddLocation":
					{
						LocationId = int.Parse(param["Id"]);
						JS.Write("location_add('{0}','{1}','{2}');", Resx.GetString("lblAddition") + " " + Resx.GetString("Inv_msgLocation"), LocationId, tvLocation.ID);
					}
					break;
				case "EditLocation":
					{
						LocationId = int.Parse(param["Id"]);
						if (LocationId == 0)
						{
							ShowMessage(Resx.GetString("Inv_lblCannotEditRootLocation"), Resx.GetString("lblAttention") + "!", MessageStatus.Attention);
							break;
						}
						JS.Write("location_edit('{0}','{1}','{2}');", Resx.GetString("lblEdit") + " " + Resx.GetString("Inv_msgLocation"), LocationId, tvLocation.ID);
					}
					break;
				case "SocketAdd":
					JS.Write($"v4_grid.multiWinEditable('{gridSockets.ID}','{Guid.NewGuid()}',false,'{0}');");
					break;
				case "TypeWorkPlaceChanged":
					{
						var id = param["Id"];
						var val = param["val"];
						var check = param["check"];
						//var parent = param["parent"];
						//var l = param["l"];
						//var name = param["name"];
						var cbid = param["cbid"];

						if (id == "-1") break;
						var isErr = false;
						//var ItemID_L = id + "," + l;

						var sqlParams = new Dictionary<string, object>
			{
			    {"@КодРасположения", id},
			    {"@РабочееМесто", check == "1" ? val : "0"}
			};

						try
						{
							DBManager.ExecuteNonQuery(SQLQueries.UPDATE_Расположения_РабочееМесто, CommandType.Text, Config.DS_user, sqlParams);
						}
						catch (Exception ex)
						{
							ShowMessage(ex.Message, cbid, Resx.GetString("alertError"));
							isErr = true;
						}


						if (isErr)
							ResetCurCheckBox(val, check);
						if (check == "1" && !isErr)
							ResetCheckBox(val);

						JS.Write("document.getElementById('{0}').disabled = false; ", cbid);

						if (!isErr)
							JS.Write("v4_reloadNode('tvLocation', '{0}');", _location.Parent);

						JS.Write("$('#{0}').focus();", cbid);

					}

					break;
				case "OfficeChanged":
					{
						var id = param["Id"];
						var val = param["val"];
						var check = param["check"];
						//var parent = param["parent"];
						//var l = param["l"];
						//var name = param["name"];
						var cbid = param["cbid"];

						if (id == "-1") break;
						var isErr = false;
						//var ItemID_L = id + "," + l;

						var sqlParams = new Dictionary<string, object>
			{
			    {"@КодРасположения", id},
			    {"@Офис", check == "1" ? val : "0"}
			};
						try
						{
							DBManager.ExecuteNonQuery(SQLQueries.UPDATE_Расположения_Офис, CommandType.Text, Config.DS_user, sqlParams);
						}
						catch (Exception ex)
						{
							ShowMessage(ex.Message, cbid, Resx.GetString("alertError"));
							isErr = true;
						}

						if (check == "1" && val == "3" && !isErr)
						{
							JS.Write(@"document.getElementById(""cbOffice"").checked = false;");
							//JS.Write("v4_reloadNode('tvLocation');");
							JS.Write("v4_reloadNode('tvLocation', '{0}');", _location.Parent);
						}
						else if (check == "1" && val == "1" && !isErr)
						{
							JS.Write(@"document.getElementById(""cbServer"").checked = false;");
							//JS.Write("v4_reloadNode('tvLocation');");
							JS.Write("v4_reloadNode('tvLocation', '{0}');", _location.Parent);
						}
						if (check == "0" && val == "3" && !isErr)
						{
							//JS.Write("v4_reloadNode('tvLocation');");
							JS.Write("v4_reloadNode('tvLocation', '{0}');", _location.Parent);
						}
						else if (check == "0" && val == "1" && !isErr)
						{
							//JS.Write("v4_reloadNode('tvLocation');");
							JS.Write("v4_reloadNode('tvLocation', '{0}');", _location.Parent);
						}
						else if (check == "1" && val == "3" && isErr)
						{
							JS.Write(@"document.getElementById(""cbServer"").checked = false;");
						}
						else if (check == "1" && val == "1" && isErr)
						{
							JS.Write(@"document.getElementById(""cbOffice"").checked = false;");
						}
						else if (check == "0" && val == "3" && isErr)
						{
							JS.Write(@"document.getElementById(""cbServer"").checked = true;");
						}
						else if (check == "0" && val == "1" && isErr)
						{
							JS.Write(@"document.getElementById(""cbOffice"").checked = true;");
						}

						JS.Write("document.getElementById('{0}').disabled = false; ", cbid);

						//if (!isErr)
						//    JS.Write("v4_reloadNode('tvLocation', '{0}');", _location.Parent);

						JS.Write("$('#{0}').focus();", cbid);

					}
					break;
				case "CloseLocation":
					{
						LocationId = int.Parse(param["Id"]);
						if (LocationId == 0)
							if (LocationId == 0)
							{
								ShowMessage(Resx.GetString("Inv_lblCannotHideRootLocation"), Resx.GetString("lblAttention") + "!", MessageStatus.Attention);
								break;
							}

						var msg = Resx.GetString("Inv_lblYouDefinitelyWant");
						msg = msg.Replace("0", _location.LocationClose == 0 ? Resx.GetString("lblClose") : Resx.GetString("lblOpen"));
						ShowConfirm(msg,
						    Resx.GetString("lblAttention"),
						    Resx.GetString("CONFIRM_StdCaptionYes"),
						    Resx.GetString("CONFIRM_StdCaptionNo"),
						    $"cmd('cmd', '{(_location.LocationClose == 0 ? "CloseLocationYes" : "OpenLocationYes")}');", null, null);
					}
					break;
				case "CloseLocationYes":
					{
						var sqlParams = new Dictionary<string, object>
		    {
			{"@КодРасположения", _location.Id},
			{"@Закрыто", 1}
		    };
						try
						{
							DBManager.ExecuteNonQuery(SQLQueries.UPDATE_Расположения_Закрыто, CommandType.Text, Config.DS_user, sqlParams);
							JS.Write("v4_reloadNode('tvLocation', '{0}');", _location.Parent);
						}
						catch (Exception ex)
						{
							if (ex.Message.Contains("У Вас нет прав"))
							{
								ShowMessage(Resx.GetString("Inv_NotRightChangeStatus"), Resx.GetString("alertError"));
							}
							else
								ShowMessage(ex.Message, Resx.GetString("alertError"));
						}
					}
					break;
				case "OpenLocationYes":
					{
						var sqlParams = new Dictionary<string, object>
		    {
			{"@КодРасположения", _location.Id},
			{"@Закрыто", 0}
		    };
						try
						{
							DBManager.ExecuteNonQuery(SQLQueries.UPDATE_Расположения_Закрыто, CommandType.Text, Config.DS_user, sqlParams);
							JS.Write("v4_reloadNode('tvLocation', '{0}');", _location.Parent);
						}
						catch (Exception ex)
						{
							if (ex.Message.Contains("У Вас нет прав"))
							{
								ShowMessage(Resx.GetString("Inv_NotRightChangeStatus"), Resx.GetString("alertError"));
							}
							else
								ShowMessage(ex.Message, Resx.GetString("alertError"));
						}

					}
					break;
				case "ShowCloseLocation":
					{
						tvLocation.DbSourceSettings.AddSqlParams = new Dictionary<string, object> { { "@Закрыто", Convert.ToInt32(Convert.ToBoolean(param["status"])).ToString() } };
						LoadDataLocation(LocationId);

						JS.Write("$('#btnFind_{0}').click();", tvLocation.ID);

						//JS.Write("ChangeShowCloseLocation();");
					}
					break;
				default:
					base.ProcessCommand(cmd, param);
					break;
			}
		}

		private void ResetCurCheckBox(string name, string val)
		{
			if (name == "1" && val == "1")
				JS.Write(@"document.getElementById(""cbWorkPlace"").checked = false;");
			if (name == "5" && val == "1")
				JS.Write(@"document.getElementById(""cbGuest"").checked = false;");
			if (name == "2" && val == "1")
				JS.Write(@"document.getElementById(""cbHotel"").checked = false;");
			if (name == "4" && val == "1")
				JS.Write(@"document.getElementById(""cbStore"").checked = false;");
			if (name == "3" && val == "1")
				JS.Write(@"document.getElementById(""cbEquipment"").checked = false;");
			if (name == "1" && val == "0")
				JS.Write(@"document.getElementById(""cbWorkPlace"").checked = true;");
			if (name == "5" && val == "0")
				JS.Write(@"document.getElementById(""cbGuest"").checked = true;");
			if (name == "2" && val == "0")
				JS.Write(@"document.getElementById(""cbHotel"").checked = true;");
			if (name == "4" && val == "0")
				JS.Write(@"document.getElementById(""cbStore"").checked = true;");
			if (name == "3" && val == "0")
				JS.Write(@"document.getElementById(""cbEquipment"").checked = true;");
		}

		/// <summary>
		///     Инициализация/создание кнопок меню
		/// </summary>
		private void SetMenuButtons()
		{
			var btnEdit = MenuButtons.Find(btn => btn.ID == "btnEdit");
			RemoveMenuButton(btnEdit);

			var btnSave = MenuButtons.Find(btn => btn.ID == "btnSave");
			RemoveMenuButton(btnSave);

			var btnApply = MenuButtons.Find(btn => btn.ID == "btnApply");
			RemoveMenuButton(btnApply);

			var btnReCheck = MenuButtons.Find(btn => btn.ID == "btnReCheck");
			RemoveMenuButton(btnReCheck);

			if (ReturnId.IsNullEmptyOrZero())
			{
				var btnCancel = MenuButtons.Find(btn => btn.ID == "btnCancel");
				RemoveMenuButton(btnCancel);
			}
		}

		private void ResetCheckBox(string name)
		{
			if (name != "1")
				JS.Write(@"document.getElementById(""cbWorkPlace"").checked = false;");
			if (name != "5")
				JS.Write(@"document.getElementById(""cbGuest"").checked = false;");
			if (name != "2")
				JS.Write(@"document.getElementById(""cbHotel"").checked = false;");
			if (name != "4")
				JS.Write(@"document.getElementById(""cbStore"").checked = false;");
			if (name != "3")
				JS.Write(@"document.getElementById(""cbEquipment"").checked = false;");
		}

		/// <summary>
		///     Загрузка данных в соотвтетствии с выбранным значением в дереве
		/// </summary>
		/// <param name="id">Идентификатор выбранного значения в дереве</param>
		private void LoadDataLocation(int id)
		{
			if (id == 0)
			{
				JS.Write("$('#divLocationInfo').html('');");
				JS.Write("$('#divSpecifications').html('');");
				JS.Write("$('#divPrinter').html('');");

				gridSockets.ClearGridData();
				gridEquipment.ClearGridData();
				gridEmployees.ClearGridData();
				gridPersonLocations.ClearGridData();
				gridNet.ClearGridData();

				JS.Write("$('#btnSocketAdd').hide();");
				JS.Write("$('#divLocationChanged').hide();");
				JS.Write("$('#divTerritory').hide();");
				return;
			}

			_location = new Location(id.ToString());

			Entity = _location;

			JS.Write("$('#divLocationChanged').show();");
			efChanged.SetChangeDateTime = _location.ChangedTime;
			efChanged.ChangedByID = _location.ChangedId;
			efChanged.Flush();

			var status = "";
			if (_location.LocationClose == 1) status = " (закрыто)";
			JS.Write("$('#divLocationInfo').html('{0}');",
			    HttpUtility.JavaScriptStringEncode("#" + _location.Id + " " + _location.NamePath1 + status));
			RenderLocationSpecifications();
			RenderNearPrinter();
			SetSocketGridDataSource();
			JS.Write(gridSockets.GеtRowCount() == 0 ? "$('#btnSocketAdd').show();" : "$('#btnSocketAdd').hide();");

			SetNetGridDataSource();

			SetEmployeeGridDataSource();
			SetEqupmentGridDataSource();
			SetPersonLocationsGridDataSource();

			efTerritory.Value = _location.TerritoryId.ToString();
			JS.Write("$('#divTerritory').show();");


		}

		/// <summary>
		///     Отрисовка закладки "Характеристики"
		/// </summary>
		private void RenderLocationSpecifications()
		{
			var w = new StringWriter();
			var tempParent = string.IsNullOrEmpty(_location.Parent) ? -1 : int.Parse(_location.Parent);

			var spec = new Dictionary<int, List<string>>
	    {
		{1, new List<string> {"cbWorkPlace", "TypeWorkPlaceChanged", "1", Resx.GetString("Inv_lblWorkplace"), _location.WorkPlace == 1 ? "checked" : ""}},
		{2, new List<string> {"cbGuest", "TypeWorkPlaceChanged", "5", Resx.GetString("Inv_lblGuestWorkplaceShiftWork"), _location.WorkPlace == 5 ? "checked" : ""}},
		{3, new List<string> {"cbHotel", "TypeWorkPlaceChanged", "2", Resx.GetString("Inv_lblHotelRoom"), _location.WorkPlace == 2 ? "checked" : ""}},
		{4, new List<string> {"cbStore", "TypeWorkPlaceChanged", "4", Resx.GetString("Inv_lblEquipmentWarehouse"), _location.WorkPlace == 4 ? "checked" : ""}},
		{5, new List<string> {"cbEquipment", "TypeWorkPlaceChanged", "3", Resx.GetString("Inv_lblEquipmentLocated"), _location.WorkPlace == 3 ? "checked" : ""}},
		{6, new List<string> {"cbOffice", "OfficeChanged", "1", Resx.GetString("Inv_lblOffice"), _location.Office == 1 ? "checked" : ""}},
		{7, new List<string> {"cbServer", "OfficeChanged", "3", Resx.GetString("Inv_lblLocationServer"), _location.Office == 3 ? "checked" : ""}}
	    };

			foreach (var sp in spec)
			{
				w.Write(
				    "<div class='predicate_block'>" +
				    "<div class='inline_predicate_block_text'><input id=\"{0}\" {10} TabIndex=0 {2} type=checkbox " +
				    "onclick=\"this.disabled=true; cmd('cmd', '{3}', 'id', {4}, 'val', {5}, 'check', this.checked ? 1 : 0, 'parent', {6}, 'l', {7}, 'name', '{8}', 'cbid', this.id);\" " +
				    "/></div><div class='inline_predicate_block_text'>&nbsp;<label for=\"{0}\">{9}</label></div></div>",
				    sp.Value[0], sp.Key, sp.Value[4], sp.Value[1], _location.Id, sp.Value[2], tempParent, _location.L, _location.Name, sp.Value[3], HasUpdate ? "" : "disabled");
			}

			JS.Write("$('#divSpecifications').html('{0}');", HttpUtility.JavaScriptStringEncode(w.ToString()));
		}

		/// <summary>
		///     Отрисовка названий близлежащих принтеров
		/// </summary>
		private void RenderNearPrinter()
		{
			var w = new StringWriter();
			var sqlParams = new Dictionary<string, object>
	    {
		{"@L", _location.L},
		{"@R", _location.R}
	    };

			var dtPrinter = DBManager.GetData(SQLQueries.SELECT_БлижайшийПринтер, Config.DS_user, CommandType.Text, sqlParams);

			if (dtPrinter != null && dtPrinter.Rows.Count > 0)
			{
				var nearPrinter = dtPrinter.Rows[0]["СетевоеИмя"].ToString();
				int? idloc = dtPrinter.Rows[0]["КодРасположения"].Equals(DBNull.Value) ? (int?)null : Convert.ToInt32(dtPrinter.Rows[0]["КодРасположения"]);
				if (string.IsNullOrEmpty(nearPrinter))
					w.Write("");
				else
				{
					w.Write(Resx.GetString("Inv_lblNearestPrinter") + ": ");
					if (idloc == null || !idloc.HasValue)
						w.Write(nearPrinter);
					else
						RenderLinkLocation(w, $"lPrn{idloc.Value}", idloc.Value.ToString(), nearPrinter, NtfStatus.Empty, ($"Открыть расположение принтера {dtPrinter.Rows[0]["Расположение"]}").Trim());
				}
			}
			else
				w.Write("");

			JS.Write("$('#divPrinter').html('{0}');", HttpUtility.JavaScriptStringEncode(w.ToString()));
		}

		/// <summary>
		///     Отрисовка таблицы розеток
		/// </summary>
		private void SetSocketGridDataSource()
		{
			var sqlParams = new Dictionary<string, object> { { "@КодРасположения", _location.Id } };
			var listColumnVisible = new List<string>
	    {
		"КодРозетки",
		"ПодключеноТелефонныйНомер",
		"ПодключеноЛокальнаяСеть",
		"ПодключеноТелефонныйНомер",
		"КодТелефонногоНомера",
		"КодОборудования",
		"Изменил",
		"ПолныйНомер",
		"ТелефонныеНомераКодСотрудника",
		"ТелефонныеНомераСотрудник",
		"ТелефонныеНомераПодключено",
		"КодЛокальнойСети",
		"СетевоеИмяПорт",
		"ЛокальнаяСетьКодСотрудника",
		"ЛокальнаяСетьСотрудник",
		"ЛокальнаяСетьПодключено",
		"Подключено",
		"КодРасположения"
	    };
			var listBitColumn = new List<string>
	    {
		"Работает"
	    };

			var listTextAlignCenter = new List<string>
	    {
		"Работает"
	    };

			gridSockets.ShowGroupPanel = false;
			gridSockets.SortParamPrefix = "InvLocSocketSort";
			gridSockets.ShowFilterOptions = false;
			gridSockets.ExistServiceColumn = true;
			gridSockets.ExistServiceColumnDetail = false;
			gridSockets.RowsPerPage = 100;
			gridSockets.ShowPageBar = false;
			gridSockets.IsFixedHeader = false;
			gridSockets.EmptyDataString = Resx.GetString("Inv_msgNoSocketsAtLocation");
			gridSockets.SetDataSource(SQLQueries.SELECT_РозеткиВРасположении, Config.DS_user, CommandType.Text, sqlParams);

			gridSockets.Settings.SetColumnDisplayVisible(listColumnVisible, false);
			gridSockets.Settings.SetColumnNoWrapText("ИзменилФИО");
			gridSockets.Settings.SetColumnHeaderAlias("ИзменилФИО", Resx.GetString("lblSocketChangedBy"));
			gridSockets.Settings.SetColumnHrefEmployee("ИзменилФИО", "Изменил");

			gridSockets.Settings.SetColumnNoWrapText("Изменено");
			gridSockets.Settings.SetColumnLocalTime("Изменено");
			gridSockets.Settings.SetColumnHeaderAlias("Изменено", Resx.GetString("lblSocketChanged"));

			gridSockets.Settings.SetColumnBitFormat(listBitColumn);
			gridSockets.Settings.SetColumnTextAlign(listTextAlignCenter, "center");

			gridSockets.SetServiceColumnAdd("socketAdd", Resx.GetString("Inv_lblAddSocket"));

			gridSockets.IsMultiWinEdit = true;
			gridSockets.EditPage = "SocketForm.aspx";
			gridSockets.EditParam = string.Format("&locationid={0}&gridId={1}", _location.Id, gridSockets.ID);
			gridSockets.EditHeight = 279;
			gridSockets.EditWidth = 599;
			gridSockets.EditTitle = Resx.GetString("Inv_lblSocketEditing");

			//gridSockets.Settings.SetSortingColumns("Розетка", "Работает", "Примечание", "Подключено", "ИзменилФИО", "Изменено");
			gridSockets.Settings.SetColumnSortName("ПодключеноURL", "Подключено");
			gridSockets.Settings.SetColumnFilterName("ПодключеноURL", "Подключено");

			gridSockets.Settings.SetColumnFilterValueBoolean("Работает", new Dictionary<bool, string> { { false, Resx.GetString("CONFIRM_StdCaptionNo") }, { true, Resx.GetString("CONFIRM_StdCaptionYes") } });

			if (tvLocation.ReturnType == "socket")
			{
				gridSockets.ExistServiceColumnReturn = true;
				gridSockets.SetServiceColumnReturn("_return", new List<string> { "КодРозетки", "КодРозетки" },
				    Resx.GetString("ppBtnChoose"));
				var condition = new List<object> { "" };

				if (!gridSockets.RenderConditionServiceColumnReturn.ContainsKey("Подключено"))
					gridSockets.RenderConditionServiceColumnReturn.Add("Подключено", condition);
			}
			/*
			gridSockets.Settings.SetColumnHrefByClause("Подключено",
			    new Dictionary<string, Dictionary<string, string>>
			    {
				{
				    "КодТелефонногоНомера",
				    new Dictionary<string, string> {{"ПодключеноТелефонныйНомер", Config.tel_form}}
				},
				{
				    "КодОборудования",
				    new Dictionary<string, string> {{"ПодключеноЛокальнаяСеть", Config.equipment_form}}
				}
			    });
			*/


			gridSockets.MessageDeleteConfirm = Resx.GetString("Inv_msgDeleteSoketConfirm");
			gridSockets.Settings.SetColumnHeaderAlias("ПодключеноURL", Resx.GetString("Inv_lblConnected"));
			gridSockets.Settings.SetColumnHeaderAlias("Работает", Resx.GetString("Inv_lblSocketWorks"));

			gridSockets.Settings.SetColumnHeaderAlias("Розетка", Resx.GetString("Inv_lblSocket"));
			gridSockets.Settings.SetColumnHeaderAlias("Примечание", Resx.GetString("Inv_lblSocketNote"));

			gridSockets.Settings.SetColumnRender("ПодключеноURL", RenderColumn);

			gridSockets.SetServiceColumnEdit("socket_edit", new List<string> { "КодРозетки", "КодРасположения" }, Resx.GetString("Inv_msgEditSocket"));

			gridSockets.SetServiceColumnDelete("socket_delete", new List<string> { "КодРозетки" },
			    new List<string> { "Розетка" }, Resx.GetString("Inv_msgDeleteSocket"));


			RefreshGridData();

		}

		private void RefreshGridData()
		{
			gridSockets.RefreshGridData();
		}

		private void RenderColumn(TextWriter w, DataRow dr, int? rowIndex = null, int? rowsCount = null)
		{
			var url = string.Empty;
			var sbAdvProp = new StringBuilder();
			sbAdvProp.AppendFormat(" title=\"{0}\" ", Resx.GetString("Inv_lblConnected"));
			w.Write("<td {0}>", sbAdvProp);

			if (!dr["ПолныйНомер"].ToString().IsNullEmptyOrZero())
			{
				url = Config.tel_form + "?id=" + dr["КодТелефонногоНомера"];
				w.Write(Resx.GetString("lPhones") + ": ");
				RenderLink(w, dr["ПолныйНомер"].ToString(), url, Resx.GetString("Inv_lblGoToPhoneNumber"), "", "КодТелефонногоНомера");

				if (!dr["ТелефонныеНомераСотрудник"].ToString().IsNullEmptyOrZero())
				{
					w.Write(" ");
					var htmlId = Guid.NewGuid().ToString();

					RenderLinkPerson(w, htmlId, dr["ТелефонныеНомераКодСотрудника"].ToString(), dr["ТелефонныеНомераСотрудник"].ToString(), CallerTypeEnum.Employee);

				}

				if (!dr["ТелефонныеНомераПодключено"].ToString().IsNullEmptyOrZero())
				{
					w.Write(" (" + dr["ТелефонныеНомераПодключено"] + ")");
				}
			}

			if (!dr["СетевоеИмяПорт"].ToString().IsNullEmptyOrZero())
			{
				url = Config.net_form + "?id=" + dr["КодЛокальнойСети"];
				RenderLink(w, dr["СетевоеИмяПорт"].ToString(), url, Resx.GetString("Inv_lblGoToLocalNetwork"), "", "КодЛокальнойСети");

				if (!dr["ЛокальнаяСетьСотрудник"].ToString().IsNullEmptyOrZero())
				{
					w.Write(" ");
					var htmlId = Guid.NewGuid().ToString();

					RenderLinkPerson(w, htmlId, dr["ЛокальнаяСетьКодСотрудника"].ToString(), dr["ЛокальнаяСетьСотрудник"].ToString(), CallerTypeEnum.Employee);

				}

				if (!dr["ЛокальнаяСетьПодключено"].ToString().IsNullEmptyOrZero())
				{
					var netString = dr["ЛокальнаяСетьПодключено"].ToString();
					w.Write(" (");
					var charSeparators = new[] { ',', ' ', ';' };
					var netList = netString.Split(charSeparators);


					foreach (var net in netList)
					{
						TextWriter linkWriter = new StringWriter();
						if (!net.Trim().IsNullEmptyOrZero())
						{
							var sqlParams = new Dictionary<string, object> { { "@СетевоеИмя", net.Trim() } };
							var dt = DBManager.GetData(SQLQueries.SELECT_Оборудование_По_СетевомуИмени, Config.DS_user,
							    CommandType.Text, sqlParams);

							if (dt.Rows.Count > 0)
							{
								url = Config.equipment_form + "?id=" + dt.Rows[0]["КодОборудования"];
								RenderLink(linkWriter, net, url, Resx.GetString("Inv_lblGoToEquipment"), "", "КодОборудования");

								netString = Regex.Replace(netString, @"\b(?!;,\s)" + net + @"(?<!;,\s)\b", linkWriter.ToString());
							}
						}
					}

					w.Write(netString);
					w.Write(")");
				}
			}

		}

		/// <summary>
		///     Отрисовка таблицы локальной сети
		/// </summary>
		private void SetNetGridDataSource()
		{
			var sqlParams = new Dictionary<string, object> { { "@КодРасположения", _location.Id } };

			var listColumnVisible = new List<string>
	    {
		"КодЛокальнойСети", "КодОборудования", "КодРозетки", "КодСотрудника", "Изменил"
	    };

			gridNet.SortParamPrefix = "InvLocNetSort";
			gridNet.ShowGroupPanel = false;
			gridNet.ExistServiceColumn = false;
			gridNet.ExistServiceColumnDetail = false;
			gridNet.RowsPerPage = 60;
			gridNet.ShowPageBar = true;
			gridNet.IsFixedHeader = true;

			gridNet.SetDataSource(SQLQueries.SELECT_ЛокальнаяСетьВРасположении, Config.DS_user, CommandType.Text, sqlParams);

			gridNet.Settings.SetFilteredColumns("Stack", "Порт", "Розетка", "Подключено", "Примечания", "Сотрудник", "ИзменилСотрудник", "Изменено");

			gridNet.Settings.SetColumnDisplayVisible(listColumnVisible, false);
			gridNet.Settings.SetColumnNoWrapText("Сотрудник");
			gridNet.Settings.SetColumnHrefEmployee("Сотрудник", "КодСотрудника");
			gridNet.Settings.SetColumnHeaderAlias("Сотрудник", Resx.GetString("Inv_lblEmployee"));
			gridNet.Settings.SetColumnHeaderAlias("ИзменилСотрудник", Resx.GetString("lblSocketChangedBy"));

			gridNet.Settings.SetColumnHref("ЛокальнаяСеть", "КодЛокальнойСети", Config.net_form);
			gridNet.Settings.SetColumnHeaderAlias("ЛокальнаяСеть", "");
			gridNet.Settings.SetColumnRender("ЛокальнаяСеть", RenderColumnHrefNet);

			gridNet.Settings.SetColumnHref("Stack", "КодОборудования", Config.equipment_form);

			gridNet.Settings.SetColumnNoWrapText("Изменено");
			gridNet.Settings.SetColumnLocalTime("Изменено");
			gridNet.Settings.SetColumnHeaderAlias("Изменено", Resx.GetString("lblChanged"));
			gridNet.Settings.SetColumnHrefEmployee("ИзменилСотрудник", "Изменил");

			gridNet.Settings.SetColumnHeaderAlias("Порт", Resx.GetString("Inv_lblPort"));
			gridNet.Settings.SetColumnHeaderAlias("Розетка", Resx.GetString("Inv_lblSocket"));
			gridNet.Settings.SetColumnHeaderAlias("Подключено", Resx.GetString("Inv_lblConnected"));
			gridNet.Settings.SetColumnHeaderAlias("Примечания", Resx.GetString("Inv_lblNote"));

			gridNet.Settings.SetColumnRender("Подключено", RenderColumnNet);

			gridNet.RefreshGridData();

			JS.Write(gridNet.GеtRowCount() == 0 ? "$('#divNet').hide();" : "$('#divNet').show();");
		}

		private void RenderColumnNet(TextWriter w, DataRow dr, int? rowIndex = null, int? rowsCount = null)
		{
			var url = string.Empty;
			var sbAdvProp = new StringBuilder();
			w.Write("<td {0}>", sbAdvProp);
			sbAdvProp.AppendFormat(" title=\"{0}\" ", Resx.GetString("Inv_lblConnected"));

			if (!dr["Подключено"].ToString().IsNullEmptyOrZero())
			{
				var netString = dr["Подключено"].ToString();

				var charSeparators = new[] { ',', ' ', ';' };
				var netList = netString.Split(charSeparators);

				foreach (var net in netList)
				{
					TextWriter linkWriter = new StringWriter();
					if (!net.Trim().IsNullEmptyOrZero())
					{
						var sqlParams = new Dictionary<string, object> { { "@СетевоеИмя", net.Trim() } };
						var dt = DBManager.GetData(SQLQueries.SELECT_Оборудование_По_СетевомуИмени, Config.DS_user,
						    CommandType.Text, sqlParams);

						if (dt.Rows.Count > 0)
						{
							url = Config.equipment_form + "?id=" + dt.Rows[0]["КодОборудования"];
							RenderLink(linkWriter, net, url, Resx.GetString("Inv_lblGoToEquipment"), "", "КодОборудования");

							netString = Regex.Replace(netString, @"\b(?!;,\s)" + net + @"(?<!;,\s)\b", linkWriter.ToString());
						}
					}
				}

				w.Write(netString);
				w.Write("</td>");
			}

		}

		private void RenderColumnHrefNet(TextWriter w, DataRow dr, int? rowIndex = null, int? rowsCount = null)
		{
			w.Write("<td>");
			TextWriter linkWriter = new StringWriter();
			RenderLink(linkWriter, "<span tabindex='0' title='" + Resx.GetString("Inv_lblLocalNetwork") + "' class='ui-icon ui-icon-pencil' style='cursor:pointer'/>", Config.net_form + "?id=" + dr["КодЛокальнойСети"] + $"&idpp={IDPage}" + "&gridId=gridNet", "", Resx.GetString("Inv_lblGoToLocalNetwork"), false);
			w.Write(linkWriter.ToString());
			w.Write("</td>");
		}

		/// <summary>
		///     Отрисовка таблицы сотрудников
		/// </summary>
		private void SetEmployeeGridDataSource()
		{
			var sqlParams = new Dictionary<string, object> { { "@КодРасположения", _location.Id } };

			var listColumnVisible = new List<string>
	    {
		"КодСотрудника",
		"КодРасположения",
		"Расположение"
	    };

			gridEmployees.ShowGroupPanel = false;
			gridEmployees.SortParamPrefix = "InvLocEmplSort";
			gridEmployees.ShowFilterOptions = false;
			gridEmployees.ExistServiceColumn = false;
			gridEmployees.ExistServiceColumnDetail = false;
			gridEmployees.RowsPerPage = 100;
			gridEmployees.ShowPageBar = false;
			gridEmployees.IsFixedHeader = false;
			gridEmployees.EmptyDataString = Resx.GetString("Inv_msgNoEmployeesAtLocation");
			gridEmployees.SetDataSource(SQLQueries.SELECT_СотрудникиВРасположении, Config.DS_user, CommandType.Text,
			    sqlParams);
			gridEmployees.Settings.SetColumnDisplayVisible(listColumnVisible, false);
			gridEmployees.Settings.SetColumnNoWrapText("Сотрудник");
			gridEmployees.Settings.SetColumnNoWrapText("Состояние");
			gridEmployees.Settings.SetColumnHrefEmployee("Сотрудник", "КодСотрудника");
			gridEmployees.Settings.SetColumnHeaderAlias("Сотрудник", Resx.GetString("Inv_lblEmployee"));
			gridEmployees.Settings.SetColumnHeaderAlias("Принтер", "Принтер по-умолчанию");

			gridEmployees.Settings.SetColumnRender("Принтер", RenderColumn_Printer);

			gridEmployees.RefreshGridData();
		}

		private void RenderColumn_Printer(TextWriter w, DataRow dr, int? rowIndex = null, int? rowsCount = null)
		{
			w.Write("<td>");

			if (string.IsNullOrEmpty(dr["Принтер"].ToString()))
				w.Write("");
			else
			{
				if (dr["КодРасположения"] == null || dr["КодРасположения"].Equals(DBNull.Value))
					w.Write(dr["Принтер"]);
				else
				{
					var rowId = Guid.NewGuid().ToString();
					RenderLinkLocation(w, rowId, dr["КодРасположения"].ToString(), dr["Принтер"].ToString(), NtfStatus.Empty, ($"Открыть расположение принтера {dr["Расположение"]}").Trim());
				}

			}

			w.Write("</td>");
		}

		/// <summary>
		///     Отрисовка таблицы оборудования
		/// </summary>
		private void SetEqupmentGridDataSource()
		{
			var sqlParams = new Dictionary<string, object> { { "@КодРасположения", _location.Id } };

			var listColumnVisible = new List<string>
	    {
		"КодОборудования",
		"КодСотрудника"
	    };

			var listBitColumn = new List<string>
	    {
		"IT"
	    };

			var listSaveSettingsColumn = new List<string>
	    {
		"Оборудование"
	    };

			var listTextAlignCenter = new List<string>
	    {
		"IT"
	    };

			gridEquipment.FilterParamPrefix = "InvLocEqptFilter";
			gridEquipment.SortParamPrefix = "InvLocEqptSort";
			gridEquipment.IsFixedHeader = false;

			gridEquipment.ExistServiceColumn = false;
			gridEquipment.ExistServiceColumnDetail = false;
			gridEquipment.RowsPerPage = 50;
			gridEquipment.EmptyDataString = Resx.GetString("Inv_msgNoEquipmentAtLocation");

			gridEquipment.SetDataSource(SQLQueries.SELECT_ОборудованиеВРасположении, Config.DS_user, CommandType.Text, sqlParams);

			gridEquipment.Settings.SetColumnHeaderAlias("МодельОборудования", Resx.GetString("Inv_lblEquipment"));
			gridEquipment.Settings.SetColumnHeaderAlias("СетевоеИмя", "Сетевое имя");
			gridEquipment.Settings.SetColumnHeaderAlias("ПримечаниеВРасположении", Resx.GetString("Inv_lblEquipmentLocationNote"));
			gridEquipment.Settings.SetColumnHeaderAlias("Сотрудник", Resx.GetString("Inv_lblEmployee"));

			gridEquipment.Settings.SetColumnDisplayVisible(listColumnVisible, false);
			gridEquipment.Settings.SetColumnBitFormat(listBitColumn);
			gridEquipment.Settings.SetColumnTextAlign(listTextAlignCenter, "center");
			//gridEquipment.Settings.SetFilteredColumns("IT");

			//gridEquipment.Settings.SetColumnSaveSettings(listSaveSettingsColumn, false);

			gridEquipment.Settings.SetColumnNoWrapText("Сотрудник");
			gridEquipment.Settings.SetColumnHref("МодельОборудования", "КодОборудования", Config.equipment_form);
			gridEquipment.Settings.SetColumnHrefEmployee("Сотрудник", "КодСотрудника");

			gridEquipment.Settings.SetColumnFilterValueBoolean("IT", new Dictionary<bool, string> { { false, Resx.GetString("Inv_lblNotIT") }, { true, Resx.GetString("Inv_lblIT") } });

			gridEquipment.RefreshGridData();
		}

		/// <summary>
		///     Отрисовка таблицы расположения Лиц
		/// </summary>
		private void SetPersonLocationsGridDataSource()
		{
			var sqlParams = new Dictionary<string, object> { { "@КодРасположения", _location.Id } };

			var listColumnUnVisible = new List<string>
	    {
		"КодЛица"
	    };

			gridPersonLocations.ShowFilterOptions = false;
			gridPersonLocations.SortParamPrefix = "InvLocPersonSort";
			gridPersonLocations.ShowGroupPanel = false;
			gridPersonLocations.ExistServiceColumn = false;
			gridPersonLocations.ExistServiceColumnDetail = false;
			gridPersonLocations.RowsPerPage = 100;
			gridPersonLocations.ShowPageBar = false;
			gridPersonLocations.IsFixedHeader = false;
			gridPersonLocations.EmptyDataString = " ";
			gridPersonLocations.SetDataSource(SQLQueries.SELECT_РасположенияЛицВРасположении, Config.DS_user, CommandType.Text, sqlParams);
			gridPersonLocations.Settings.SetColumnDisplayVisible(listColumnUnVisible, false);
			gridPersonLocations.Settings.SetColumnHeaderAlias("Компания", "Расположение лиц");
			gridPersonLocations.Settings.SetColumnHrefPerson("Компания", "КодЛица");
			gridPersonLocations.IsFixedHeader = false;

			gridPersonLocations.RefreshGridData();

		}

		/// <summary>
		///     Отрисовка количества сотрудников в расположении
		/// </summary>
		private void LoadUserCount(int id)
		{
			var userList = string.Empty;
			var sqlParams = new Dictionary<string, object> { { "@КодРасположения", id } };
			var dt = DBManager.GetData(SQLQueries.SELECT_РаботающиеСотрудникиВРасположении, Config.DS_user,
			    CommandType.Text, sqlParams);

			for (var i = 0; i < dt.Rows.Count; i++) userList += dt.Rows[i]["Сотрудник"] + "\\r\\n";

			if (userList.Length > 0) JS.Write("$('#img_{0}').attr('title','{1}');", id, userList);
		}

		/// <summary>
		///     Сформировать сообщение об ошибках
		/// </summary>
		public void RenderErrors(List<string> li, string text = null)
		{
			using (var w = new StringWriter())
			{
				foreach (var l in li)
					w.Write("<div style='white-space: nowrap;'>{0}</div>", l);

				ShowMessage(w + text, Resx.GetString("errIncorrectlyFilledField"), MessageStatus.Error, "", 500, 200);
			}
		}

		protected override void EntityInitialization(Entity copy = null)
		{
		}

		protected void efTerritory_OnChanged(object sender, ProperyChangedEventArgs e)
		{
			var sqlParams = new Dictionary<string, object>
	    {
		{"@КодРасположения", _location.Id},
		{"@КодТерритории", string.IsNullOrEmpty(efTerritory.Value)? null : efTerritory.Value }
	    };

			try
			{
				DBManager.ExecuteNonQuery(SQLQueries.UPDATE_Расположения_Территория, CommandType.Text, Config.DS_user, sqlParams);
			}
			catch (Exception ex)
			{
				ShowMessage(ex.Message, Resx.GetString("alertError"), Resx.GetString("alertError"));
				efTerritory.Value = efTerritory.OriginalValue;
			}

		}
	}
}