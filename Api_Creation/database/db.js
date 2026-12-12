require('dotenv').config();//we want link from which store in .env file 

const { Pool } = require('pg');//pg stand for node-postgres it's a library . and also it manages multiple reusable database connection instead f opening close one or every request .

const pool = new Pool({ // Creates a connection pool between this server and database
    connectionString: process.env.DATABASE_URL,// get link from .env and store in connectionString variable .
    ssl: { rejectUnauthorized: false },
});

async function initDb(){
    await pool.query(`
        CREATE TABLE IF NOT EXISTS users(
            id SERIAL PRIMARY KEY,  
            name TEXT,
            age INTEGER,
            place TEXT,
            technologies TEXT[] DEFAULT '{}',
            info JSONB DEFAULT '{}'::jsonb
        );
    `);
    console.log('Connected to Neon PostgreSQL');
}

module.exports = { pool,initDb};