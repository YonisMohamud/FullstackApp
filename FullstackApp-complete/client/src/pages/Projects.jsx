import React, {useEffect, useState} from 'react'
import { Link } from 'react-router-dom'
import axios from 'axios'

export default function Projects(){
  const [list, setList] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)

  useEffect(()=>{
    const api = process.env.REACT_APP_API_URL || 'http://localhost:5000'
    axios.get(`${api}/api/projects`).then(r=>{setList(r.data); setLoading(false)}).catch(e=>{setError(e.message); setLoading(false)})
  },[])

  if(loading) return <div>Loading...</div>
  if(error) return <div>Error: {error}</div>

  return (
    <div>
      <h2>Projects</h2>
      <ul>
        {list.map(p => (
          <li key={p.id}><Link to={`/projects/${p.id}`}>{p.title}</Link></li>
        ))}
      </ul>
    </div>
  )
}
