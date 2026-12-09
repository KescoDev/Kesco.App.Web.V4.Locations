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
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Kesco.Lib.BaseExtention.Enums.Controls;
using Kesco.Lib.Entities.Corporate;
using Kesco.Lib.Log;
using Kesco.Lib.Web.SignalR;

namespace Kesco.App.Web.V4.Locations
{
    /// <summary>
    ///     Класс формы Locations
    /// </summary>
    public partial class SocketForm : EntityPage
    {
        #region declaration, property, field

        protected Socket socket;
        protected string socketId;
        protected string gridid;
        protected int locationId;
        #endregion


        /// <summary>
        ///     Конструктор по умолчанию
        /// </summary>
        public SocketForm()
        {
            HelpUrl = "hlp/help.htm?id=1";
        }

        public override string HelpUrl { get; set; }

        protected override void EntityInitialization(Entity copy = null)
        {
            Entity = new Socket();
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
                socketId = Request.QueryString["id"];
                gridid = Request.QueryString["gridid"];
                locationId = Int32.Parse(Request.QueryString["locationid"]);
                if (ParentPage == null)
                {
                    ShowMessage(Resx.GetString("errRetrievingPageObject"), Resx.GetString("errPrinting"),
                        MessageStatus.Error);
                    return;
                }

                if (!string.IsNullOrEmpty(socketId) && socketId != "0")
                {
                    socket = new Socket(socketId);
                    if (socket == null || socket.Id == "0")
                        throw new LogicalException(Resx.GetString("TTN_ ERRMoveStockInitialized"), "",
                            Assembly.GetExecutingAssembly().GetName(), Priority.Info);
                }
                else
                {
                    socket = new Socket();
                    socket.IsActive = true;
                    efChanged.ChangedByID = null;
                }

                SetInitValue();

            }

            Entity = socket;

            efSocket.BindStringValue = socket.SocketBind;
            efWork.BindStringValue = socket.IsActiveBind;
            efNote.BindStringValue = socket.NotesBind;

            efWork.Checked = socket.IsActive;

            base.EntityFieldInit();

            if (!V4IsPostBack)
            {

                efSocket.OriginalValue = efSocket.Value;
                efWork.OriginalValue = efWork.Value;
                efNote.OriginalValue = efNote.Value;
            }
        }

        /// <summary>
        ///     Инициализация контролов
        /// </summary>
        private void SetInitValue()
        {
            efLocation_New.BeforeSearch += s => efLocation_New.Filter.WorkPlace.Value = "0,1,2,3,4,5";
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
            efChanged.SetChangeDateTime = socket.ChangedTime;
            efChanged.ChangedByID = socket.ChangedId;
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
                case "SocketAndNetRefresh":
                    ConnectedFieldFlush();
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
            var isNew = socket.Id.IsNullEmptyOrZero();
            List<string> validList;

            if (ValidateSocket(out validList))
                try
                {
                    var sqlParams = new Dictionary<string, object>
                    {
                        {"@КодРозетки", socket.Id},
                        {"@КодРасположения", locationId},
                        {"@Розетка", efSocket.Value},
                        {"@Работает", efWork.Value},
                        {"@Примечание", efNote.Value}
                    };

                    DBManager.ExecuteScalar(isNew ? SQLQueries.INSERT_Розетки : SQLQueries.UPDATE_Розетки,
                        CommandType.Text,
                        Config.DS_user, sqlParams);

                    if (efLocation_New.Value != "")
                    {
                        sqlParams = new Dictionary<string, object>
                        {
                            {"@КодРозетки", socket.Id},
                            {"@КодРасположения", efLocation_New.Value}
                        };
                        DBManager.ExecuteNonQuery(SQLQueries.MOVE_Розетки, CommandType.Text, Config.DS_user, sqlParams);
                    }

                    V4DropWindow();
                    //JS.Write("parent.socket_Records_Save('{0}',{1});", isNew, socketId);
                }
                catch (Exception ex)
                {
                    var msg = ex.Message.Replace("Транзакция завершилась в триггере. Выполнение пакета прервано.", "");
                    ShowMessage(msg, Resx.GetString("alertError"));
                }
            else
                RenderErrors(validList, "<br/> " + Resx.GetString("_Msg_НеСохраняется"));

        }

        /// <summary>
        ///     Проверка корректности вводимых полей розетки
        /// </summary>
        protected bool ValidateSocket(out List<string> errors)
        {
            errors = new List<string>();

            if (efSocket.Value.IsNullEmptyOrZero())
                errors.Add(Resx.GetString("Inv_msgNoSocketName"));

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

        protected string RenderConnectedField(TextWriter w)
        {
            var socketTable = DBManager.GetData(SQLQueries.SELECT_РозеткаВРасположении,
                Config.DS_user,
                CommandType.Text, new Dictionary<string, object> {{"@КодРозетки", EntityId}});

            if (socketTable.Rows.Count > 0)
            {
                var dr = socketTable.Rows[0];

                var url = string.Empty;
                if (!dr["ПолныйНомер"].ToString().IsNullEmptyOrZero())
                {
                    url = Config.tel_form + "?id=" + dr["КодТелефонногоНомера"];
                    w.Write("Тел: ");
                    RenderLink(w, dr["ПолныйНомер"].ToString(), url, Resx.GetString("Inv_lblGoToPhoneNumber"), "", "ПолныйНомер");
                    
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
                        var charSeparators = new[] {',', ' ', ';'};
                        var netList = netString.Split(charSeparators);

                        foreach (var net in netList)
                        {
                            TextWriter linkWriter = new StringWriter();
                            if (!net.Trim().IsNullEmptyOrZero())
                            {
                                var sqlParams = new Dictionary<string, object> {{"@СетевоеИмя", net.Trim()}};
                                var dt = DBManager.GetData(SQLQueries.SELECT_Оборудование_По_СетевомуИмени,
                                    Config.DS_user,
                                    CommandType.Text, sqlParams);

                                if (dt.Rows.Count > 0)
                                {
                                    url = Config.equipment_form + "?id=" + dt.Rows[0]["КодОборудования"];
                                    RenderLink(linkWriter, net, url, Resx.GetString("Inv_lblGoToEquipment"), "", "КодОборудования");
                                    
                                    netString = Regex.Replace(netString, @"\b(?!;,\s)" + net + @"(?<!;,\s)\b",
                                        linkWriter.ToString());
                                }
                            }
                        }

                        w.Write(netString);
                        w.Write(")");
                    }
                }

                return w.ToString();
            }

            return "";
        }

        /// <summary>
        ///     Отправка клиенту скрипта с изменениями
        /// </summary>
        public void ConnectedFieldFlush()
        {
            using (var w = new StringWriter())
            {
                RenderConnectedField(w);
                JS.Write(
                    "if(document.getElementById('ConnectedFieldDiv')) document.getElementById('ConnectedFieldDiv').innerHTML={0};",
                    HttpUtility.JavaScriptStringEncode(w.ToString(), true));
            }

        }
    }
}