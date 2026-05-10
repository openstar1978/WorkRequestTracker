import { useEffect, useMemo, useState } from "react";
import axios from "axios";

import {
  useReactTable,
  getCoreRowModel,
  getSortedRowModel,
  getPaginationRowModel,
  flexRender,
} from "@tanstack/react-table";

function App() {
  const [data, setData] = useState([]);

  const [search, setSearch] = useState("");

  const [sorting, setSorting] = useState([]);

  const [editingId, setEditingId] = useState(null);

  const [editValues, setEditValues] = useState({});

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const response = await axios.post(
        "https://localhost:44303/api/WorkRequest/GetWorks",
      );

      setData(response.data);
    } catch (error) {
      console.error(error);
    }
  };

  // SEARCH

  const filteredData = useMemo(() => {
    return data.filter(
      (item) =>
        item.title?.toLowerCase().includes(search.toLowerCase()) ||
        item.clientName?.toLowerCase().includes(search.toLowerCase()) ||
        item.priority?.toLowerCase().includes(search.toLowerCase()) ||
        item.status?.toLowerCase().includes(search.toLowerCase()),
    );
  }, [data, search]);

  // DELETE

  const handleDelete = (id) => {
    if (window.confirm("Delete this record?")) {
      const updated = data.filter((x) => x.id !== id);

      setData(updated);
    }
  };

  // EDIT

  const handleEdit = (row) => {
    setEditingId(row.id);

    setEditValues({
      title: row.title,
      clientName: row.clientName,
      priority: row.priority,
      status: row.status,
    });
  };

  const handleSave = (id) => {
    const updated = data.map((item) => {
      if (item.id === id) {
        return {
          ...item,
          ...editValues,
        };
      }

      return item;
    });

    setData(updated);

    setEditingId(null);
  };

  // COLUMNS

  const columns = useMemo(
    () => [
      {
        accessorKey: "title",
        header: "Title",
        cell: ({ row }) =>
          editingId === row.original.id ? (
            <input
              value={editValues.title}
              onChange={(e) =>
                setEditValues({
                  ...editValues,
                  title: e.target.value,
                })
              }
            />
          ) : (
            row.original.title
          ),
      },

      {
        accessorKey: "clientName",
        header: "Client",
        cell: ({ row }) =>
          editingId === row.original.id ? (
            <input
              value={editValues.clientName}
              onChange={(e) =>
                setEditValues({
                  ...editValues,
                  clientName: e.target.value,
                })
              }
            />
          ) : (
            row.original.clientName
          ),
      },

      {
        accessorKey: "priority",
        header: "Priority",
      },

      {
        accessorKey: "status",
        header: "Status",
      },

      {
        accessorKey: "dueDate",
        header: "Due Date",

        cell: ({ row }) =>
          row.original.dueDate
            ? new Date(row.original.dueDate).toLocaleDateString()
            : "-",
      },

      {
        header: "Actions",

        cell: ({ row }) => (
          <div>
            {editingId === row.original.id ? (
              <button onClick={() => handleSave(row.original.id)}>Save</button>
            ) : (
              <button onClick={() => handleEdit(row.original)}>Edit</button>
            )}

            <button
              onClick={() => handleDelete(row.original.id)}
              style={{ marginLeft: "10px" }}
            >
              Delete
            </button>
          </div>
        ),
      },
    ],
    [editingId, editValues],
  );

  // TABLE

  const table = useReactTable({
    data: filteredData,

    columns,

    state: {
      sorting,
    },

    onSortingChange: setSorting,

    getCoreRowModel: getCoreRowModel(),

    getSortedRowModel: getSortedRowModel(),

    getPaginationRowModel: getPaginationRowModel(),
  });

  return (
    <div style={{ padding: "20px" }}>
      <h2>Work Request Tracker</h2>

      {/* SEARCH */}

      <input
        type="text"
        placeholder="Search..."
        value={search}
        onChange={(e) => setSearch(e.target.value)}
        style={{
          padding: "8px",
          marginBottom: "15px",
          width: "300px",
        }}
      />

      {/* TABLE */}

      <table
        border="1"
        cellPadding="10"
        width="100%"
        style={{ borderCollapse: "collapse" }}
      >
        <thead>
          {table.getHeaderGroups().map((headerGroup) => (
            <tr key={headerGroup.id}>
              {headerGroup.headers.map((header) => (
                <th
                  key={header.id}
                  onClick={header.column.getToggleSortingHandler()}
                  style={{
                    cursor: "pointer",
                    background: "#f3f3f3",
                  }}
                >
                  {flexRender(
                    header.column.columnDef.header,
                    header.getContext(),
                  )}

                  {{
                    asc: " 🔼",
                    desc: " 🔽",
                  }[header.column.getIsSorted()] ?? null}
                </th>
              ))}
            </tr>
          ))}
        </thead>

        <tbody>
          {table.getRowModel().rows.map((row) => (
            <tr key={row.id}>
              {row.getVisibleCells().map((cell) => (
                <td key={cell.id}>
                  {flexRender(cell.column.columnDef.cell, cell.getContext())}
                </td>
              ))}
            </tr>
          ))}
        </tbody>
      </table>

      {/* PAGINATION */}

      <div style={{ marginTop: "20px" }}>
        <button
          onClick={() => table.previousPage()}
          disabled={!table.getCanPreviousPage()}
        >
          Previous
        </button>

        <span style={{ margin: "0 15px" }}>
          Page {table.getState().pagination.pageIndex + 1} of{" "}
          {table.getPageCount()}
        </span>

        <button
          onClick={() => table.nextPage()}
          disabled={!table.getCanNextPage()}
        >
          Next
        </button>
      </div>
    </div>
  );
}

export default App;
