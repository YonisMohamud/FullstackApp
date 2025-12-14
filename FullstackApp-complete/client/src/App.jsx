import React from 'react'
import { Link, Outlet } from 'react-router-dom'

export default function App(){
  return (
    <div style={{padding:20}}>
      <header>
        <h1>FullstackApp</h1>
        <nav>
          <Link to="/">Projects</Link> | <Link to="/create">Create</Link>
        </nav>
      </header>
      <main style={{marginTop:20}}>
        <Outlet />
      </main>
    </div>
  )
}
