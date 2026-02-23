using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics.Tables
{
    public class Table<TRow, TColumn, TData>
        where TColumn : IComparable
        where TRow : IComparable
    {
        public readonly List<TRow> Rows = new List<TRow>();
        public readonly List<TColumn> Columns = new List<TColumn>();
        public readonly List<Cell<TRow, TColumn, TData>> Cells = new List<Cell<TRow, TColumn, TData>>();
        public Open<TRow, TColumn, TData> Open { get; private set; }
        public Existed<TRow, TColumn, TData> Existed { get; private set; }

        public Table()
        {
            Open = new Open<TRow, TColumn, TData>(this);
            Existed = new Existed<TRow, TColumn, TData>(this);
        }

        public void AddColumn(TColumn column)
        {
            if (!Columns.Contains(column))
                Columns.Add(column);
        }

        public void AddRow(TRow row)
        {
            if (!Rows.Contains(row))
                Rows.Add(row);
        }

        public Cell<TRow, TColumn, TData> GetCellByRowAndColumn(TRow row, TColumn column)
        {
            foreach (Cell<TRow, TColumn, TData> cell in Cells)
            {
                if (cell.Row.CompareTo(row) == 0 && cell.Column.CompareTo(column) == 0)
                {
                    return cell;
                }
            }

            return null;
        }
    }

    public class Cell<TRow, TColumn, TData>
    {
        public readonly TRow Row;
        public readonly TColumn Column;
        public TData Data;
        public Cell(TRow row, TColumn column, TData data)
        {
            Row = row;
            Column = column;
            Data = data;
        }
    }

    public class Open<TRow, TColumn, TData>
        where TColumn : IComparable
        where TRow : IComparable
    {
        public readonly Table<TRow, TColumn, TData> Table;

        public Open(Table<TRow, TColumn, TData> table)
        {
            Table = table;
        }

        public TData this[TRow row, TColumn column]
        {
            get 
            {
                Cell<TRow, TColumn, TData> cell = Table.GetCellByRowAndColumn(row, column);

                return cell != null ? cell.Data : default; 
            }

            set
            {
                if (!Table.Rows.Contains(row))
                    Table.Rows.Add(row);

                if (!Table.Columns.Contains(column))
                    Table.Columns.Add(column);

                Cell<TRow, TColumn, TData> cell = Table.GetCellByRowAndColumn(row, column);

                if (cell == null)
                {
                    Table.Cells.Add(new Cell<TRow, TColumn, TData>(row, column, value));
                }
                else
                {
                    cell.Data = value;
                }
            }
        }
    }

    public class Existed<TRow, TColumn, TData>
        where TColumn : IComparable
        where TRow : IComparable
    {
        public readonly Table<TRow, TColumn, TData> Table;

        public Existed(Table<TRow, TColumn, TData> table)
        {
            Table = table;
        }

        public TData this[TRow row, TColumn column]
        {
            get
            {
                if (!Table.Rows.Contains(row) || !Table.Columns.Contains(column))
                    throw new ArgumentException();

                Cell<TRow, TColumn, TData> cell = Table.GetCellByRowAndColumn(row, column);

                return cell != null ? cell.Data : default;
            }

            set
            {
                if (!Table.Rows.Contains(row) || !Table.Columns.Contains(column))
                    throw new ArgumentException();

                Cell<TRow, TColumn, TData> cell = Table.GetCellByRowAndColumn(row, column);

                if (cell == null)
                {
                    Table.Cells.Add(new Cell<TRow, TColumn, TData>(row, column, value));
                }
                else
                {
                    cell.Data = value;
                }
            }
        }
    }
}
