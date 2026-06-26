using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using lab4;

namespace lab4Tests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestBookCreation()
        {
            Book book = new Book("Generic Book", "John Smith");

            Assert.AreEqual("Generic Book", book.Title);
            Assert.AreEqual("John Smith", book.Author);
            Assert.AreEqual("Generic Book by John Smith", book.GetInfo());
        }

        [TestMethod]
        public void TestMagazineCreation()
        {
            Magazine magazine = new Magazine("Tech Weekly", "Jane Doe", 12);

            Assert.AreEqual("Tech Weekly", magazine.Title);
            Assert.AreEqual("Jane Doe", magazine.Author);
            Assert.AreEqual(12, magazine.IssueNumber);
            Assert.AreEqual("Tech Weekly - Issue 12", magazine.GetInfo());
        }

        [TestMethod]
        public void TestEbookCreation()
        {
            Ebook ebook = new Ebook("Learn C#", "Mark Jones", 5);

            Assert.AreEqual("Learn C#", ebook.Title);
            Assert.AreEqual("Mark Jones", ebook.Author);
            Assert.AreEqual(5, ebook.FileSizeMB);
            Assert.AreEqual("Learn C# (Ebook, 5MB)", ebook.GetInfo());
        }

        [TestMethod]
        public void TestTextbookCreation()
        {
            Textbook textbook = new Textbook("OOP Guide", "Alan Brooks", "Software Design");

            Assert.AreEqual("OOP Guide", textbook.Title);
            Assert.AreEqual("Alan Brooks", textbook.Author);
            Assert.AreEqual("Software Design", textbook.Subject);
            Assert.AreEqual("OOP Guide - Subject: Software Design", textbook.GetInfo());
        }

        [TestMethod]
        public void TestBookWithEmptyTitle()
        {
            Assert.ThrowsException<ArgumentException>(() =>
            {
                Book book = new Book("", "John Smith");
            });
        }

        [TestMethod]
        public void TestMagazineWithNegativeIssueNumber()
        {
            Assert.ThrowsException<ArgumentException>(() =>
            {
                Magazine magazine = new Magazine("Invalid Magazine", "Jane Doe", -1);
            });
        }

        [TestMethod]
        public void TestTextbookWithEmptySubject()
        {
            Assert.ThrowsException<ArgumentException>(() =>
            {
                Textbook textbook = new Textbook("OOP Guide", "Alan Brooks", "");
            });
        }
    }
}