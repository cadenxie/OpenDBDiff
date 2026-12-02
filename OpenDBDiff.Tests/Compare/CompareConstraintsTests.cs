using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenDBDiff.Abstractions.Schema;
using OpenDBDiff.Abstractions.Schema.Model;
using OpenDBDiff.SqlServer.Schema.Compare;
using OpenDBDiff.SqlServer.Schema.Model;
using OpenDBDiff.SqlServer.Schema.Options;
using System;
using System.Collections.Generic;

namespace OpenDBDiff.Tests.Compare.Tests
{
    [TestClass()]
    public class CompareConstraintsTests
    {
        private int idStorage = 0;

        private int getId()
        {
            return ++idStorage;
        }

        private Database CreateDatabase(string name)
        {
            Database database = new Database();
            database.Info = new DatabaseInfo()
            {
                Collation = "SQL_Latin1_General_CP1_CI_AS",
                Database = name
            };
            database.Options = new SqlOption();
            database.Id = getId();
            database.Name = name;
            return database;
        }

        private Table CreateTable(Database database)
        {
            Table table = new Table(database);
            table.Name = "Example";
            table.Owner = "dbo";
            table.Id = getId();
            database.Tables.Add(table);
            return table;
        }

        private Constraint CreatePrimaryKey(Table table, string name, params string[] columns)
        {
            Constraint primaryKey = new Constraint(table);
            primaryKey.Name = name;
            primaryKey.Owner = "dbo";
            primaryKey.Type = Constraint.ConstraintType.PrimaryKey;
            primaryKey.Id = getId();
            int keyOrder = 1;
            foreach (string column in columns)
            {
                ConstraintColumn constraintColumn = new ConstraintColumn(primaryKey);
                constraintColumn.Name = column;
                constraintColumn.KeyOrder = keyOrder++;
                constraintColumn.Id = getId();
                primaryKey.Columns.Add(constraintColumn);
            }
            table.Constraints.Add(primaryKey);
            return primaryKey;
        }

        private string Compare(Table originTable, Table destinationTable)
        {
            new CompareConstraints().GenerateDifferences<Table>(originTable.Constraints, destinationTable.Constraints);
            ((Database)originTable.Parent).ActionMessage.Add(originTable);
            return originTable.Constraints.ToSqlDiff().ToSQL();
        }

        [TestMethod()]
        public void PrimaryKeyWithSameColumnsAndDifferentName_ShouldNotGenerateScript()
        {
            Database originDatabase = CreateDatabase("Origin");
            Table originTable = CreateTable(originDatabase);
            CreatePrimaryKey(originTable, "PK_Example", "Id");

            Database destinationDatabase = CreateDatabase("Destination");
            Table destinationTable = CreateTable(destinationDatabase);
            CreatePrimaryKey(destinationTable, "PK_Example_2", "Id");

            string sql = Compare(originTable, destinationTable);

            Assert.AreEqual(string.Empty, sql);
            Assert.AreEqual(ObjectStatus.Original, originTable.Constraints[0].Status);
        }

        [TestMethod()]
        public void CompositePrimaryKeyWithSameColumnsAndDifferentName_ShouldNotGenerateScript()
        {
            Database originDatabase = CreateDatabase("Origin");
            Table originTable = CreateTable(originDatabase);
            CreatePrimaryKey(originTable, "PK_Example", "Id", "Code");

            Database destinationDatabase = CreateDatabase("Destination");
            Table destinationTable = CreateTable(destinationDatabase);
            CreatePrimaryKey(destinationTable, "PK_Example_2", "Id", "Code");

            string sql = Compare(originTable, destinationTable);

            Assert.AreEqual(string.Empty, sql);
            Assert.AreEqual(ObjectStatus.Original, originTable.Constraints[0].Status);
        }

        [TestMethod()]
        public void PrimaryKeyWithSameNameAndDifferentColumns_ShouldDropAndAddConstraint()
        {
            Database originDatabase = CreateDatabase("Origin");
            Table originTable = CreateTable(originDatabase);
            CreatePrimaryKey(originTable, "PK_Example", "Id");

            Database destinationDatabase = CreateDatabase("Destination");
            Table destinationTable = CreateTable(destinationDatabase);
            CreatePrimaryKey(destinationTable, "PK_Example", "Code");

            string sql = Compare(originTable, destinationTable);

            Assert.IsTrue(sql.Contains("DROP CONSTRAINT [PK_Example]"));
            Assert.IsTrue(sql.Contains("ADD CONSTRAINT [PK_Example] PRIMARY KEY"));
            Assert.AreEqual(ObjectStatus.Alter, originTable.Constraints[0].Status);
        }

        [TestMethod()]
        public void PrimaryKeyWithDifferentNameAndDifferentColumns_ShouldDropOldNameAndAddNewName()
        {
            Database originDatabase = CreateDatabase("Origin");
            Table originTable = CreateTable(originDatabase);
            CreatePrimaryKey(originTable, "PK_Example", "Id");

            Database destinationDatabase = CreateDatabase("Destination");
            Table destinationTable = CreateTable(destinationDatabase);
            CreatePrimaryKey(destinationTable, "PK_Example_2", "Code");

            string sql = Compare(originTable, destinationTable);

            Assert.IsTrue(sql.Contains("DROP CONSTRAINT [PK_Example]"));
            Assert.IsTrue(sql.Contains("ADD CONSTRAINT [PK_Example_2] PRIMARY KEY"));
        }

        [TestMethod()]
        public void UniqueConstraintWithDifferentName_ShouldStillGenerateScript()
        {
            Database originDatabase = CreateDatabase("Origin");
            Table originTable = CreateTable(originDatabase);
            Constraint originUnique = new Constraint(originTable);
            originUnique.Name = "UQ_Example";
            originUnique.Owner = "dbo";
            originUnique.Type = Constraint.ConstraintType.Unique;
            originUnique.Id = getId();
            ConstraintColumn originColumn = new ConstraintColumn(originUnique);
            originColumn.Name = "Code";
            originColumn.Id = getId();
            originUnique.Columns.Add(originColumn);
            originTable.Constraints.Add(originUnique);

            Database destinationDatabase = CreateDatabase("Destination");
            Table destinationTable = CreateTable(destinationDatabase);
            Constraint destinationUnique = new Constraint(destinationTable);
            destinationUnique.Name = "UQ_Example_2";
            destinationUnique.Owner = "dbo";
            destinationUnique.Type = Constraint.ConstraintType.Unique;
            destinationUnique.Id = getId();
            ConstraintColumn destinationColumn = new ConstraintColumn(destinationUnique);
            destinationColumn.Name = "Code";
            destinationColumn.Id = getId();
            destinationUnique.Columns.Add(destinationColumn);
            destinationTable.Constraints.Add(destinationUnique);

            string sql = Compare(originTable, destinationTable);

            Assert.IsTrue(sql.Contains("DROP CONSTRAINT [UQ_Example]"));
            Assert.IsTrue(sql.Contains("ADD CONSTRAINT [UQ_Example_2] UNIQUE"));
        }
    }
}
