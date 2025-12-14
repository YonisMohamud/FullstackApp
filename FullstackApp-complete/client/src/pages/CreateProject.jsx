import React, {useState} from 'react'
import axios from 'axios'
import { useNavigate } from 'react-router-dom'

export default function CreateProject(){
  const [title, setTitle] = useState('')
  const [description, setDescription] = useState('')
  const [userId, setUserId] = useState(1)
  const [tags, setTags] = useState('')
  const [error, setError] = useState(null)
  const navigate = useNavigate()

  const submit = async (e) => {
    e.preventDefault()
    const api = process.env.REACT_APP_API_URL || 'http://localhost:5000'
    try{
      await axios.post(`${api}/api/projects`, { title, description, userId, tags: tags.split(',').map(t=>t.trim()).filter(Boolean) })
      navigate('/')
    }catch(e){ setError(e.message) }
  }

  return (
    <div>
      <h2>Create Project</h2>
      {error && <div style={{color:'red'}}>{error}</div>}
      <form onSubmit={submit}>
        <div>
          <label>Title</label><br/>
          <input value={title} onChange={e=>setTitle(e.target.value)} required />
        </div>
        <div>
          <label>Description</label><br/>
          <textarea value={description} onChange={e=>setDescription(e.target.value)} />
        </div>
        <div>
          <label>UserId</label><br/>
          <input type="number" value={userId} onChange={e=>setUserId(+e.target.value)} required />
        </div>
        <div>
          <label>Tags (comma separated)</label><br/>
          <input value={tags} onChange={e=>setTags(e.target.value)} />
        </div>
        <button type="submit">Create</button>
      </form>
    </div>
  )
}
