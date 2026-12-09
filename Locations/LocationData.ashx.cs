using Kesco.Lib.BaseExtention;
using Kesco.Lib.Localization;
using Kesco.Lib.Web.Controls.V4.TreeView;
using System;
using System.Collections.Specialized;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using SQLQueries = Kesco.Lib.Entities.SQLQueries;

namespace Kesco.App.Web.V4.Locations
{
    /// <summary>
    /// Сводное описание для LocationData
    /// </summary>
    public sealed class LocationData : TreeViewDataHandler
    {
        protected override string GetTreeData_Sql(string orderByField = "L", string orderByDirection = "ASC", 
            string searchText = "", string searchParam = "", string openList = "", string where = "", string addField = "", string addTable = "")
        {
            var sql = string.Empty;

            if (orderByField != "L") orderByField = dbSource.NameField;

            var orderBy = orderByField + " " + orderByDirection;

            var offConditionSql = GetOffConditionSqlString();

            if (string.IsNullOrEmpty(searchText) && string.IsNullOrEmpty(searchParam))
            {
                if (openList.IsNullEmptyOrZero())
                {
                    sql = string
                        .Format(SQLQueries.SELECT_РасположенияДанныеДляДерева,
                            string.IsNullOrEmpty(RootIds) ? "-1" : RootIds)
                        .Replace("@ADDWHERE", where);
                }
                else
                {
                    sql = string.Format(SQLQueries.SELECT_РасположенияДанныеДляДерева_State, openList)
                        .Replace("@ADDWHERE", where);
                }
            }
            else
            {
                sql = string
                    .Format(SQLQueries.SELECT_РасположенияДанныеДляДерева_ФильтрExt, string.IsNullOrEmpty(RootIds) ? "-1" : RootIds)
                    .Replace("@WHERE", where).Replace("@ADDFIELD", addField).Replace("@ADDTABLE", addTable);
            }

            sql = sql.Replace("@OFF_PARENT_CONDITION", offConditionSql[0]).Replace("@OFF_CONDITION", offConditionSql[1]);

            return sql;
        }


        /// <summary>
        /// Вывод иконок до названия
        /// </summary>
        /// <param name="dt">DataRow</param>
        /// <returns>возвращаямая строка, содержащая готовую разметку</returns>  
        protected override string GetPrefixIcon(DataRow dt)
        {
            var iconsString = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(ReturnId) && ReturnId != "2" && ReturnType != "socket")
            {
                if (string.IsNullOrWhiteSpace(ReturnCondition) || 
                        Array.Exists(ReturnCondition.Split(','), element => element.Contains(dt["workPlace"].ToString()))
                        && !dt["id"].ToString().Equals("55") && !dt["id"].ToString().Equals("86") ||
                        ReturnCondition == "-1" && !dt["id"].ToString().Equals("55") && !dt["id"].ToString().Equals("86")
                   )
                    iconsString.Append(
                        String.Format(
                            "<img src='/styles/BackToList.gif' title='Выбрать значение' onclick='v4_returnValue({0},\"{1}\");'>",
                            dt["id"], dt["Text"]));
            }

            if (dt["office"].ToString().Equals("1"))
                iconsString.Append(String.Format("<img class='treeIcon' src='/styles/House.gif' title='{0}'>", Resources.Resx.GetString("Inv_lblOffice")));

            switch (dt["workPlace"].ToString())
            {
                case "1":
                    if (dt["ОрганизованыРабочиеМеста"].ToString().Equals("0"))
                        iconsString.Append(String.Format("<img class='treeIcon' src='/styles/NotebookGrayed.gif' title='{0}'>", Resources.Resx.GetString("Inv_lblUnorganizedComputerizedWorkplace")));
                    else
                        iconsString.Append(String.Format("<img class='treeIcon' src='/styles/Notebook.gif' title='{0}'>", Resources.Resx.GetString("Inv_ComputerizedWorkplace")));
                    break;
                case "2":
                    iconsString.Append(String.Format("<img class='treeIcon' src='/styles/bed.gif' title='{0}'>", Resources.Resx.GetString("Inv_lblHotelRoom")));
                    break;
                case "3":
                    iconsString.Append(String.Format("<img class='treeIcon' src='/styles/service.gif' title='{0}'>", Resources.Resx.GetString("Inv_lblEquipment")));
                    break;
                case "4":
                    iconsString.Append(String.Format("<img class='treeIcon' src='/styles/Store.gif' title='{0}'>", Resources.Resx.GetString("Inv_lblEquipmentWarehouse")));
                    break;
                case "5":
                    iconsString.Append(String.Format("<img class='treeIcon' src='/styles/Chat.png' title='{0}'>", Resources.Resx.GetString("Inv_lblGuestWorkplace")));
                    break;
                default:
                    //iconsString.Append(String.Format("<img class='treeIcon' src='/styles/Empty.gif' title=''>"));
                    break;
            }

            return iconsString.ToString();
        }

        /// <summary>
        /// Вывод иконок до названия
        /// </summary>
        /// <param name="dt">DataRowView</param>
        /// <returns>возвращаямая строка, содержащая готовую разметку</returns>  
        protected override string GetPrefixIcon(DataRowView dt)
        {
            return GetPrefixIcon(dt.Row);
        }

        /// <summary>
        /// Вывод иконок после названия
        /// </summary>
        /// <param name="dt">DataRow</param>
        /// <returns>возвращаямая строка, содержащая готовую разметку</returns>    
        protected override string GetPostFixIcon(DataRow dt)
        {
            var iconsString = new StringBuilder();

            if (dt["ЕстьСотрудники"].ToString().Equals("1"))
                iconsString.Append(
                    String.Format("<img class='treeIcon' id='img_{0}' src='/styles/user.gif' onmouseover='ShowUsers({0})'>", dt["id"]));
            else if (!dt["ЕстьСотрудники"].ToString().Equals("0"))
                iconsString.Append(
                    String.Format("<img class='treeIcon' id='img_{0}' src='/styles/users.gif' onmouseover='ShowUsers({0})'>", dt["id"]));

            return iconsString.ToString();
        }

        /// <summary>
        /// Вывод иконок после названия
        /// </summary>
        /// <param name="dt">DataRowView</param>
        /// <returns>возвращаямая строка, содержащая готовую разметку</returns>
        protected override string GetPostFixIcon(DataRowView dt)
        {
            return GetPostFixIcon(dt.Row);
        }

        /// <summary>
        ///     Определение цвета текста
        /// </summary>
        /// <param name="dt">DataRowView</param>
        /// <returns>возвращаямая строка, содержащая цвет</returns>
        protected override string GetColor(string status)
        {
            switch (status)
            {
                case "1":
                    return "gray";
                default:
                    return "black";
            }
        }


    }
}