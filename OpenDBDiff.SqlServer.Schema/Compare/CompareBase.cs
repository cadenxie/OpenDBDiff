using OpenDBDiff.Abstractions.Schema;
using OpenDBDiff.Abstractions.Schema.Model;
using OpenDBDiff.SqlServer.Schema.Generates;
using OpenDBDiff.SqlServer.Schema.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OpenDBDiff.SqlServer.Schema.Compare
{
    internal abstract class CompareBase<T> where T : ISchemaBase
    {
        protected virtual void DoUpdate<Root>(SchemaList<T, Root> originFields, T node) where Root : ISchemaBase
        {

        }

        protected virtual void DoNew<Root>(SchemaList<T, Root> originFields, T node) where Root : ISchemaBase
        {
            T newNode = node;//.Clone(originFields.Parent);
            newNode.Parent = originFields.Parent;
            newNode.Status = ObjectStatus.Create;
            originFields.Add(newNode);
        }

        protected void DoDelete(T node)
        {
            node.Status = ObjectStatus.Drop;
        }

        public void GenerateDifferences<Root>(SchemaList<T, Root> originFields, SchemaList<T, Root> destinationFields) where Root : ISchemaBase
        {
            bool has = true;
            int destinationIndex = 0;
            int originIndex = 0;
            int destinationCount = destinationFields.Count;
            int originCount = originFields.Count;
            T node;

            while (has)
            {
                has = false;
                if (destinationCount > destinationIndex)
                {
                    node = destinationFields[destinationIndex];
                    Generate.RaiseOnCompareProgress("Comparing Destination {0}: [{1}]", node.ObjectType, node.Name);
                    if (!Exists(originFields, node))
                    {
                        Generate.RaiseOnCompareProgress("Adding {0}: [{1}]", node.ObjectType, node.Name);
                        DoNew<Root>(originFields, node);
                    }
                    else
                    {
                        Generate.RaiseOnCompareProgress("Updating {0}: [{1}]", node.ObjectType, node.Name);
                        DoUpdate<Root>(originFields, node);
                    }

                    destinationIndex++;
                    has = true;
                }

                if (originCount > originIndex)
                {
                    node = originFields[originIndex];
                    Generate.RaiseOnCompareProgress("Comparing Source {0}: [{1}]", node.ObjectType, node.Name);
                    if (!Exists(destinationFields, node))
                    {
                        Generate.RaiseOnCompareProgress("Deleting {0}: [{1}]", node.ObjectType, node.Name);
                        DoDelete(node);
                    }

                    originIndex++;
                    has = true;
                }
            }
        }

        /// <summary>
        /// Indica si el objeto indicado ya existe en la colección.
        /// Por defecto se lo busca por su nombre completo, pero las subclases pueden sobrescribir
        /// este método para comparar por otro criterio (por ejemplo, las columnas de una Primary Key,
        /// cuyo nombre no se tiene en cuenta).
        /// </summary>
        protected virtual bool Exists<Root>(SchemaList<T, Root> fields, T node) where Root : ISchemaBase
        {
            return fields.Contains(node.FullName);
        }

        /// <summary>
        /// Devuelve el objeto de la colección que corresponde al objeto indicado.
        /// Por defecto se lo busca por su nombre completo, pero las subclases pueden sobrescribir
        /// este método para buscarlo por otro criterio (por ejemplo, las columnas de una Primary Key,
        /// cuyo nombre no se tiene en cuenta).
        /// </summary>
        protected virtual T Find<Root>(SchemaList<T, Root> fields, T node) where Root : ISchemaBase
        {
            return fields[node.FullName];
        }

        protected static void CompareExtendedProperties(ISQLServerSchemaBase origin, ISQLServerSchemaBase destination)
        {
            List<ExtendedProperty> dropList = (from node in origin.ExtendedProperties
                                               where !destination.ExtendedProperties.Exists(item => item.Name.Equals(node.Name, StringComparison.CurrentCultureIgnoreCase))
                                               select node).ToList<ExtendedProperty>();
            List<ExtendedProperty> addList = (from node in destination.ExtendedProperties
                                              where !origin.ExtendedProperties.Exists(item => item.Name.Equals(node.Name, StringComparison.CurrentCultureIgnoreCase))
                                              select node).ToList<ExtendedProperty>();
            dropList.ForEach(item => { item.Status = ObjectStatus.Drop; });
            addList.ForEach(item => { item.Status = ObjectStatus.Create; });
            origin.ExtendedProperties.AddRange(addList);
        }
    }
}
