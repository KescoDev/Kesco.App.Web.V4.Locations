using Kesco.Lib.BaseExtention;
using Kesco.Lib.DALC;
using Kesco.Lib.Entities;
using Kesco.Lib.Web.Controls.V4.Common;
using Kesco.Lib.Web.Settings;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Reflection;
using Kesco.Lib.BaseExtention.Enums.Controls;
using Kesco.Lib.Log;
using Kesco.Lib.Web.SignalR;

namespace Kesco.App.Web.V4.Locations
{
    /// <summary>
    ///     Класс формы Locations
    /// </summary>
    public partial class LocationForm : EntityPage
    {
        #region declaration, property, field

        protected Location location;
        protected string locationId;
        protected string parentId;
        protected string idParentPage;

        #endregion


        /// <summary>
        ///     Конструктор по умолчанию
        /// </summary>
        public LocationForm()
        {
            HelpUrl = "hlp/help.htm?id=1";
        }

        public override string HelpUrl { get; set; }

        protected override void EntityInitialization(Entity copy = null)
        {
            Entity = new Location();
        }

        /// <summary>
        ///     Событие пред-загрузки страницы
        /// </summary>
        /// <param name="sender">Объект страницы</param>
        /// <param name="e">Аргументы</param>
        protected void Page_PreInit(object sender, EventArgs e)
        {
        }

        /// <summary>
        ///     Инициализация контролов
        /// </summary>
        protected override void EntityFieldInit()
        {
            if (!V4IsPostBack)
            {
                locationId = Request.QueryString["id"];
                parentId = Request.QueryString["parentid"];
                idParentPage = Request.QueryString["idpp"];

                ParentPage = KescoHub.GetPage(idParentPage) as EntityPage;
                if (ParentPage == null)
                {
                    ShowMessage(Resx.GetString("errRetrievingPageObject"), Resx.GetString("errPrinting"),
                        MessageStatus.Error);
                    return;
                }

                if (!string.IsNullOrEmpty(locationId) && locationId != "0")
                {
                    location = new Location(locationId);
                    if (location == null || location.Id == "0")
                        throw new LogicalException(Resx.GetString("TTN_ ERRMoveStockInitialized"), "",
                            Assembly.GetExecutingAssembly().GetName(), Priority.Info);
                }
                else
                {
                    location = new Location();
                    efChanged.ChangedByID = null;
                }

                SetInitValue();

            }

            Entity = location;

            efNode.Value = location.ShortName;

            base.EntityFieldInit();

            if (!V4IsPostBack)
            {
                efNode.OriginalValue = efNode.Value;
            }

        }

        /// <summary>
        ///     Инициализация контролов
        /// </summary>
        private void SetInitValue()
        {
            if (!string.IsNullOrEmpty(locationId) && locationId != "0")
            {
                divLocationPatch.Value = location.NamePath1.Replace("_", " ");
            }
            else
            {
                if (parentId != "0")
                {
                    var sqlParams = new Dictionary<string, object> {{"@id", parentId}};
                    var dt = DBManager.GetData(SQLQueries.SELECT_РасположениеПоID, Config.DS_user, CommandType.Text,
                        sqlParams);
                    divLocationPatch.Value = dt.Rows[0]["РасположениеPath1"].ToString().Replace("_", " ");
                }
                else
                {
                    divLocationPatch.Value = "Расположения";
                }
            }
        }

        protected string RenderHeader()
        {
            using (var w = new StringWriter())
            {
                try
                {
                    var btnEdit = MenuButtons.Find(btn => btn.ID == "btnEdit");
                    RemoveMenuButton(btnEdit);

                    var btnSave = MenuButtons.Find(btn => btn.ID == "btnSave");
                    btnSave.Text = Resx.GetString("cmdOK");
                    btnSave.OnClick = "cmdasync('cmd', 'SaveAndClose');";

                    var btnApply = MenuButtons.Find(btn => btn.ID == "btnApply");
                    btnApply.OnClick = "cmdasync('cmd', 'Save');";
                    RemoveMenuButton(btnApply);

                    var btnReCheck = MenuButtons.Find(btn => btn.ID == "btnReCheck");
                    RemoveMenuButton(btnReCheck);

                    RenderButtons(w);
                }
                catch (Exception e)
                {
                    var dex = new DetailedException(Resx.GetString("TTN_errFailedGenerateButtons") + ": " + e.Message,
                        e);
                    Logger.WriteEx(dex);
                    throw dex;
                }

                return w.ToString();
            }
        }

        /// <summary>
        ///     Событие загрузки страницы
        /// </summary>
        /// <param name="sender">Объект страницы</param>
        /// <param name="e">Аргументы</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!V4IsPostBack)
                BindField();
        }

        /// <summary>
        /// </summary>
        private void BindField()
        {
            efChanged.SetChangeDateTime = location.ChangedTime;
            efChanged.ChangedByID = location.ChangedId;
            efChanged.Flush();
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
                case "Save":
                case "SaveAndClose":
                    SaveData();
                    break;
                default:
                    base.ProcessCommand(cmd, param);
                    break;
            }
        }

        /// <summary>
        ///     Сохранение 
        /// </summary>
        private void SaveData()
        {
            Dictionary<string, object> sqlParams;
            var isNew = location.Id.IsNullEmptyOrZero();
            List<string> validList;

            if (ValidateLocation(isNew, out validList))
                try
                {
                    if (isNew)
                    {
                        sqlParams = new Dictionary<string, object>
                        {
                            {"@Расположение", efNode.Value},
                            {"@РабочееМесто", 0},
                            {"@Parent", parentId}
                        };
                        DBManager.ExecuteScalar(SQLQueries.INSERT_Расположения, CommandType.Text, Config.DS_user, sqlParams);
                    }
                    else
                    {
                        sqlParams = new Dictionary<string, object>
                        {
                            {"@КодРасположения", locationId},
                            {"@Расположение", efNode.Value}
                        };
                        DBManager.ExecuteNonQuery(SQLQueries.UPDATE_Расположения, CommandType.Text, Config.DS_user, sqlParams);
                    }

                    JS.Write("parent.location_Records_Save('{0}');", isNew);
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("У Вас нет прав"))
                    {
                        ShowMessage(
                            isNew
                                ? Resx.GetString("Inv_NotRightAddLocations")
                                : Resx.GetString("Inv_NotRightChangeLocations"),
                            Resx.GetString("alertError"));
                    }
                    else
                        ShowMessage(ex.Message, Resx.GetString("alertError"));
                    }
            else
                RenderErrors(validList, "<br/> " + Resx.GetString("_Msg_НеСохраняется"));

        }

        /// <summary>
        ///     Проверка корректности вводимых полей
        /// </summary>
        protected bool ValidateLocation(bool isNew, out List<string> errors)
        {
            errors = new List<string>();

            if (efNode.Value.IsNullEmptyOrZero())
                errors.Add(Resx.GetString("Inv_msgNoLocationName"));

            var result = 0;
            if (isNew)
            {
                var parameters = new Dictionary<string, object> { { "@КодРасположения", parentId }, { "@Расположение", efNode.Value } };
                result = (int)DBManager.ExecuteScalar(SQLQueries.SELECT_Расположения_ADD_EXISTS, CommandType.Text, Config.DS_user, parameters);
            }
            else
            {
                var parameters = new Dictionary<string, object> { { "@КодРасположения", locationId }, { "@Расположение", efNode.Value } };
                result = (int)DBManager.ExecuteScalar(SQLQueries.SELECT_Расположения_UPDATE_EXISTS, CommandType.Text, Config.DS_user, parameters);
            }

            if (result == 1)
            {
                errors.Add(Resx.GetString("Inv_msgLocationExists") + "<br/>"+ Resx.GetString("Inv_msgEnterOtherLocation"));
            }

            return errors.Count <= 0;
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

                ShowMessage(w + text, Resx.GetString("errIncorrectlyFilledField"), MessageStatus.Error, "", 500, 100);
            }
        }

    }
}