import { useState } from "react";

// Use localhost if React & Node are on the same PC, or 10.58.41.245 if calling from another PC
const API_URL = "http://localhost:9900/api/users";

export default function Data() {
  const [users, setUsers] = useState([]);
  const [userId, setUserId] = useState("");
  const [name, setName] = useState("");
  const [age, setAge] = useState("");
  const [place, setPlace] = useState("");
  const [technologies, setTechnologies] = useState("");
  const [status, setStatus] = useState("");

  const buildPayload = () => ({
    name: name || undefined,
    age: age ? Number(age) : undefined,
    place: place || undefined,
    technologies: technologies
      ? technologies.split(",").map((t) => t.trim()).filter(Boolean)
      : undefined,
  });

  // 1. GET DATA
  const handleGetData = async () => {
    setStatus("Fetching data...");
    try {
      const res = await fetch(API_URL);
      const data = await res.json();
      if (!res.ok) throw new Error(data.message || `HTTP ${res.status}`);
      setUsers(data.database || []);
      setStatus(`Fetched ${(data.database || []).length} user(s).`);
    } catch (err) {
      setStatus(`Error: ${err.message}`);
    }
  };

  // 2. ADD DATA (POST)
  const handleAddData = async () => {
    setStatus("Adding user...");
    try {
      const res = await fetch(API_URL, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(buildPayload()),
      });
      const data = await res.json();
      if (!res.ok) throw new Error(data.error || `HTTP ${res.status}`);
      setStatus(`Added user (ID: ${data.user?.id}).`);
      handleGetData();
    } catch (err) {
      setStatus(`Error: ${err.message}`);
    }
  };

  // 3. UPDATE DATA (PUT)
  const handleUpdateData = async () => {
    if (!userId) return setStatus("Enter a User ID (or click a row) to update.");
    setStatus(`Updating user ${userId}...`);
    try {
      const res = await fetch(`${API_URL}/${userId}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(buildPayload()),
      });
      const data = await res.json();
      if (!res.ok) throw new Error(data.message || data.error || `HTTP ${res.status}`);
      setStatus(`Updated user ${userId}.`);
      handleGetData();
    } catch (err) {
      setStatus(`Error: ${err.message}`);
    }
  };

  // 4. DELETE DATA (DELETE)
  const handleDeleteData = async () => {
    if (!userId) return setStatus("Enter a User ID (or click a row) to delete.");
    setStatus(`Deleting user ${userId}...`);
    try {
      const res = await fetch(`${API_URL}/${userId}`, { method: "DELETE" });
      const data = await res.json();
      if (!res.ok) throw new Error(data.message || data.error || `HTTP ${res.status}`);
      setStatus(`Deleted user ${userId}.`);
      setUserId("");
      handleGetData();
    } catch (err) {
      setStatus(`Error: ${err.message}`);
    }
  };

  const selectUser = (u) => {
    setUserId(String(u.id));
    setName(u.name || "");
    setAge(u.age ?? "");
    setPlace(u.place || "");
    setTechnologies((u.technologies || []).join(", "));
  };

  return (
    <div style={{ maxWidth: "750px", margin: "2rem auto", padding: "0 1rem", fontFamily: "sans-serif" }}>
      <h2>Neon Database Controls</h2>

      {/* Inputs */}
      <div style={{ display: "grid", gap: "0.5rem", marginBottom: "1rem" }}>
        <input
          type="number"
          placeholder="User ID (required for Update / Delete)"
          value={userId}
          onChange={(e) => setUserId(e.target.value)}
        />
        <input
          placeholder="Name"
          value={name}
          onChange={(e) => setName(e.target.value)}
        />
        <input
          type="number"
          placeholder="Age"
          value={age}
          onChange={(e) => setAge(e.target.value)}
        />
        <input
          placeholder="Place"
          value={place}
          onChange={(e) => setPlace(e.target.value)}
        />
        <input
          placeholder="Technologies (comma separated, e.g. React, Node)"
          value={technologies}
          onChange={(e) => setTechnologies(e.target.value)}
        />
      </div>

      {/* 4 Action Buttons */}
      <div style={{ display: "flex", gap: "0.5rem", flexWrap: "wrap", marginBottom: "1rem" }}>
        <button type="button" onClick={handleGetData}>Get Data</button>
        <button type="button" onClick={handleAddData}>Add Data</button>
        <button type="button" onClick={handleUpdateData}>Update Data</button>
        <button type="button" onClick={handleDeleteData}>Delete Data</button>
      </div>

      {status && <p style={{ padding: "0.5rem", background: "#f4f4f4", borderRadius: "4px" }}>{status}</p>}

      {/* Results Table */}
      {users.length > 0 && (
        <table border="1" cellPadding="8" style={{ width: "100%", borderCollapse: "collapse", marginTop: "1rem" }}>
          <thead>
            <tr>
              <th>ID</th>
              <th>Name</th>
              <th>Age</th>
              <th>Place</th>
              <th>Technologies</th>
              <th>Select</th>
            </tr>
          </thead>
          <tbody>
            {users.map((u) => (
              <tr key={u.id}>
                <td>{u.id}</td>
                <td>{u.name}</td>
                <td>{u.age}</td>
                <td>{u.place}</td>
                <td>{(u.technologies || []).join(", ")}</td>
                <td>
                  <button type="button" onClick={() => selectUser(u)}>Select</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
}