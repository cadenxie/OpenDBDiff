using OpenDBDiff.Abstractions.Schema;
using OpenDBDiff.Abstractions.Schema.Model;
using OpenDBDiff.SqlServer.Schema.Model;
using System;
using System.Linq;

namespace OpenDBDiff.SqlServer.Schema.Compare
{
    internal class CompareConstraints : CompareBase<Constraint>
    {
        protected override void DoUpdate<Root>(SchemaList<Constraint, Root> originFields, Constraint node)
        {
            Constraint origin = Find(originFields, node);
            if (origin == null) return;

            if (!AreEquals(origin, node))
            {
                Constraint newNode = (Constraint)node.Clone(originFields.Parent);
                if (node.IsDisabled == origin.IsDisabled)
                {
                    newNode.Status = ObjectStatus.Alter;
                }
                else
                    newNode.Status = ObjectStatus.Alter + (int)ObjectStatus.Disabled;
                /*Si el nombre cambió, el DROP tiene que usar el nombre que tenía la constraint en la base de origen*/
                if (!String.Equals(origin.Name, newNode.Name, StringComparison.CurrentCultureIgnoreCase))
                    newNode.OriginalName = origin.Name;
                originFields[origin.FullName] = newNode;
            }
            else
            {
                if (node.IsDisabled != origin.IsDisabled)
                {
                    Constraint newNode = (Constraint)node.Clone(originFields.Parent);
                    newNode.Status = ObjectStatus.Disabled;
                    originFields[origin.FullName] = newNode;
                }
            }
        }

        protected override void DoNew<Root>(SchemaList<Constraint, Root> originFields, Constraint node)
        {
            Constraint newNode = (Constraint)node.Clone(originFields.Parent);
            newNode.Status = ObjectStatus.Create;
            originFields.Add(newNode);
        }

        /// <summary>
        /// Indica si el objeto indicado ya existe en la colección.
        /// Las Primary Keys se buscan por sus columnas, sin tener en cuenta su nombre.
        /// </summary>
        protected override bool Exists<Root>(SchemaList<Constraint, Root> fields, Constraint node)
        {
            if (node.Type == Constraint.ConstraintType.PrimaryKey)
                return FindPrimaryKey(fields, node) != null;

            return base.Exists(fields, node);
        }

        /// <summary>
        /// Devuelve la constraint de la colección que corresponde a la constraint indicada.
        /// Las Primary Keys se buscan por sus columnas, sin tener en cuenta su nombre.
        /// </summary>
        protected override Constraint Find<Root>(SchemaList<Constraint, Root> fields, Constraint node)
        {
            if (node.Type == Constraint.ConstraintType.PrimaryKey)
            {
                Constraint primaryKey = FindPrimaryKey(fields, node);
                if (primaryKey != null) return primaryKey;
            }

            return base.Find(fields, node);
        }

        /// <summary>
        /// Busca la Primary Key que corresponde a la indicada.
        /// Primero se busca por el nombre completo y, si no existe, se busca la Primary Key
        /// que tiene las mismas columnas, ya que el nombre de la Primary Key no se compara.
        /// </summary>
        private static Constraint FindPrimaryKey<Root>(SchemaList<Constraint, Root> fields, Constraint node) where Root : ISchemaBase
        {
            Constraint byName = fields[node.FullName];
            if (byName != null && byName.Type == Constraint.ConstraintType.PrimaryKey)
                return byName;

            foreach (Constraint item in fields)
            {
                if (item.Type != Constraint.ConstraintType.PrimaryKey) continue;
                if (SameColumns(item, node)) return item;
            }

            return null;
        }

        /// <summary>
        /// Compara dos constraints. Para las Primary Keys solo se comparan las columnas,
        /// el nombre de la Primary Key no se tiene en cuenta.
        /// </summary>
        private static bool AreEquals(Constraint origin, Constraint destination)
        {
            if ((origin.Type == Constraint.ConstraintType.PrimaryKey) && (destination.Type == Constraint.ConstraintType.PrimaryKey))
                return Constraint.ComparePrimaryKey(origin, destination);

            return Constraint.Compare(origin, destination);
        }

        /// <summary>
        /// Indica si dos constraints tienen las mismas columnas, en el mismo orden.
        /// </summary>
        private static bool SameColumns(Constraint origin, Constraint destination)
        {
            if (origin.Columns.Count != destination.Columns.Count) return false;

            ConstraintColumn[] originColumns = origin.Columns.OrderBy(item => item.KeyOrder).ToArray();
            ConstraintColumn[] destinationColumns = destination.Columns.OrderBy(item => item.KeyOrder).ToArray();

            for (int j = 0; j < originColumns.Length; j++)
            {
                if (originColumns[j].Name == null) return false;
                if (destinationColumns[j].Name == null) return false;
                if (!originColumns[j].Name.Equals(destinationColumns[j].Name, StringComparison.CurrentCultureIgnoreCase)) return false;
            }

            return true;
        }
    }
}
