const express = require('express');
const cors = require('cors'); // Cross Origin Resource Sharing
const { pool, initDb } = require('../database/db.js');

const app = express(); // Creates an instance of this class called express and storing the instance in app variable which is const !
const PORT = process.env.PORT || 9900; // Storing 9900 in PORT variable

app.use(cors()); // Allows browser to accept all the response
app.use(express.json()); // converting the raw(json - Javascript object notation) in-comming data from react over internet to express which converts this data to js object . 

// GET all users
app.get('/api/users', async (req, res) => {
    try {
        const { rows } = await pool.query('SELECT * FROM users ORDER BY id ASC');
        res.status(200).json({ database: rows });
    } catch (err) {
        res.status(500).json({ message: err.message });
    }
});

// POST create a user
app.post('/api/users', async (req, res) => {
    try {
        const { name, age, place, technologies, info } = req.body; /*the data received by this function is stored in "req.body" */
        const { rows } = await pool.query(
            `INSERT INTO users (name, age, place, technologies, info)
             VALUES ($1, $2, $3, $4, $5)
             RETURNING *`,
            [name ?? null, age ?? null, place ?? null, technologies ?? [], info ?? {}]
        );
        res.status(201).json({ dataset: 'user added', user: rows[0] });
    } catch (err) {
        res.status(400).json({ error: err.message });
    }
});

// PUT update a user by id
app.put('/api/users/:userid', async (req, res) => {
    try {
        const { userid } = req.params;
        const { name, age, place, technologies, info } = req.body;
        const { rows } = await pool.query(
            `UPDATE users
             SET name = COALESCE($1, name),
                 age = COALESCE($2, age),
                 place = COALESCE($3, place),
                 technologies = COALESCE($4, technologies),
                 info = COALESCE($5, info)
             WHERE id = $6
             RETURNING *`,
            [name ?? null, age ?? null, place ?? null, technologies ?? null, info ?? null, userid]
        );
        if (rows.length === 0) return res.status(404).json({ message: 'User not found' });//if there are only 10 entry and we search 12th then user not found
        res.status(200).json({ message: 'user Updated', user: rows[0] });
    } catch (err) {
        res.status(500).json({ error: err.message });
    }
});

// DELETE a user by id
app.delete('/api/users/:userid', async (req, res) => {
    try {
        const { rows } = await pool.query(
            'DELETE FROM users WHERE id = $1 RETURNING *',
            [req.params.userid]
        );
        if (rows.length === 0) return res.status(404).json({ message: 'User not found' });
        res.status(200).json({ message: 'user Deleted', user: rows[0] });
    } catch (err) {
        res.status(500).json({ error: err.message });
    }
});

initDb()
    .then(() => {
        app.listen(PORT, '0.0.0.0', () => {
            console.log(`Server running on http://localhost:${PORT}`);
        });
    })
    .catch((err) => {
        console.error('Failed to connect to DB:', err.message);
        process.exit(1);
    });