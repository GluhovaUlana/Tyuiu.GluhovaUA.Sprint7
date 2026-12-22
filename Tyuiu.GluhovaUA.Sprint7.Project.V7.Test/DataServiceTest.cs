using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using Tyuiu.GluhovaUA.Sprint7.Project.V7.Lib;

namespace Tyuiu.GluhovaUA.Sprint7.Project.V7.Test
{
    [TestClass]
    public class DataServiceTest_GUA
    {
        [TestMethod]
        public void GetAverageTotalArea_ReturnsCorrectValue()
        {
            var service = new DataService_GUA();
            var list = new List<HousingRecord_GUA>
            {
                new HousingRecord_GUA { TotalArea = 40 },
                new HousingRecord_GUA { TotalArea = 60 }
            };

            double avg = service.GetAverageTotalArea(list);
            Assert.AreEqual(50, avg, 0.01);
        }

        [TestMethod]
        public void FilterWithDebt_ReturnsOnlyDebtors()
        {
            var service = new DataService_GUA();
            var list = new List<HousingRecord_GUA>
            {
                new HousingRecord_GUA { TenantName = "Иванов", HasDebt = true },
                new HousingRecord_GUA { TenantName = "Петров", HasDebt = false }
            };

            var result = service.FilterWithDebt(list);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Иванов", result[0].TenantName);
        }
    }
}
