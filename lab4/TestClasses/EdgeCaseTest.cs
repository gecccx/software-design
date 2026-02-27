using lab4.Classes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4.TestClasses
{
    [TestClass]
    public class EdgeCaseTest
    {
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), AllowDerivedTypes = true)]
        public void TestEmptyTitleBookCreation()
        {

            Book book = new Book { Title = "", Author = "John Smith" };

        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException), AllowDerivedTypes = true)]
        public void TestInvalidMagazineCreation()
        {
            Magazine magazine = new Magazine
            {
                Title = "Invalid",
                Author = "Jane Doe",
                IssueNumber = -1
            };

        }
    }
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    internal class ExpectedExceptionAttribute : Attribute
    {
        public Type ExceptionType { get; }
        public bool AllowDerivedTypes { get; set; }

        public ExpectedExceptionAttribute(Type exceptionType)
        {
            ExceptionType = exceptionType;
        }
    }
}
