import React, {useEffect, useState} from 'react'
import { useParams } from 'react-router-dom'
import axios from 'axios'

export default function ProjectDetail(){
  const { id } = useParams()
  const [project, setProject] = useState(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)

  useEffect(()=>{
    const api = process.env.REACT_APP_API_URL || 'http://localhost:5000'
    axios.get(`${api}/api/projects/${id}`).then(r=>{setProject(r.data); setLoading(false)}).catch(e=>{setError(e.message); setLoading(false)})
  },[id])

  if(loading) return <div>Loading...</div>
  if(error) return <div>Error: {error}</div>
  if(!project) return <div>Not found</div>

  return (
    <div>
      <h2>{project.title}</h2>
      <p>{project.description}</p>
      <p><strong>User:</strong> {project.userName}</p>
      <p><strong>Tags:</strong> {project.tags?.join(', ')}</p>
    </div>
  )
}
