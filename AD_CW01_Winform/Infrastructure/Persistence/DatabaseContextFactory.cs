using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Infrastructure.Persistence
{
    internal static class DatabaseContextFactory
    {
        private static string ServerName = "192.168.2.84";
        private static string Port = "3306";
        private static string DatabaseName = "smartstaydb";
        private static string UserId = "SNuUserSS";
        private static string Password = "SS@22SNuSecu";


        private static string ConnectionString = $"Server={ServerName};Port={Port};Database={DatabaseName};User ID={UserId};Password={Password};";

        public static HotelDbContext Create()
        {
            var options = new DbContextOptionsBuilder<HotelDbContext>().UseMySQL(ConnectionString).Options;
            return new HotelDbContext(options);
        }
    }
}
