   using companyZITS.Core.Models;
using companyZITS.EF.Data;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.EF.ImportantFunctions
{
    public class ContactsFunctions
    {
        #region Constructor
        private readonly ApplicationDbContext _context;

        public ContactsFunctions(ApplicationDbContext context)
        {
            _context = context;
        }
        #endregion

        public bool IsClientIdExist(string? id) 
        {
            return _context.Contacts.Any(c => c.ClientId == id);
        }
    }
}