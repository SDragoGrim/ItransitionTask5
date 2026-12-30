import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Button, Card, Flex, Space, Table, Tag, Tooltip, Typography, message } from 'antd';
import { DeleteFilled, FireFilled, LockOutlined, UnlockOutlined } from '@ant-design/icons';


const statuses = {
    0: { text: 'Unverified', color: 'default' },
    1: { text: 'Active', color: 'green' },
    2: { text: 'Blocked', color: 'red' },
}

const columns = [
    {
        title: 'Name',
        key: 'name',
        render: (_, user) => user.fullName,
        sorter: (a, b) => a.fullName.localeCompare(b.fullName),
    },
    {
        title: 'E-mail',
        dataIndex: 'email',
        sorter: (a, b) => a.email.localeCompare(b.email),
    },
    {
        title: 'Last login',
        dataIndex: 'lastLoginAt',
        render: (date) => date ? new Date(date).toLocaleString() : 'Never',
        sorter: (a, b) => new Date(a.lastLoginAt ?? Date.now()) - new Date(b.lastLoginAt ?? Date.now()),
    },
    {
        title: 'Status',
        dataIndex: 'status',
        render: (status) => <Tag color={statuses[status].color}>{statuses[status].text}</Tag>,
        sorter: (a, b) => a.status - b.status,
    },
]

const getErrorText = async (res) => {
    const text = await res.text()
    return text;
}


const UsersPanel = () => {
    const navigate = useNavigate()
    const [users, setUsers] = useState([])
    const [selected, setSelected] = useState([])
    const [loading, setLoading] = useState(true)

    const email = localStorage.getItem('email')
    const token = localStorage.getItem('token')

    const selectedUsers = users.filter((u) => selected.includes(u.email))
    const toBlock = selectedUsers.filter((u) => u.status != 2)
    const toUnblock = selectedUsers.filter((u) => u.status == 2)
    const unverified = users.filter((u) => u.status == 0)


    const request = async (url, options) => {
        try {
            var res = await fetch(url, options)
            if (res.status == 401) {
                localStorage.removeItem('email')
                localStorage.removeItem('token')
                message.error('Please sign in again')
                navigate('/login')
                return false
            }
            if (!res.ok) {
                message.error(await getErrorText(res))
                return false
            }
            return await res.json()
        }
        catch (e) {
            message.error('Server error')
            return false
        }
    }

    const loadUsers = async () => {
        setLoading(true)
        const data = await request(`/Users?email=${encodeURIComponent(email)}&token=${token}`)
        if (data) setUsers(data)
        setLoading(false)
    }

    const changeStatus = async (list, status, successText) => {
        setLoading(true)

        var ok = await request('/ChangeStatus', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                adminEmail: email,
                adminToken: token,
                emails: list.map((u) => u.email),
                status
            })
        })

        if (ok) {
            message.success(`${successText}: ${list.length}`)

            if (list.some((u) => u.email == email)) {
                localStorage.removeItem('email')
                localStorage.removeItem('token')
                navigate('/login')
                return
            }

            setSelected([])
            await loadUsers()
        }
        setLoading(false)
    }

    const logout = async () => {
        await fetch(`/LogOut?email=${encodeURIComponent(email)}&token=${token}`,
            { method: 'POST' }
        )
        localStorage.removeItem('email')
        localStorage.removeItem('token')
        message.error(`You log out`)
        navigate('/login')
    }

    const checAccess = () => {
        if (token) {
            loadUsers()
        }
        else {
            localStorage.removeItem('email')
            localStorage.removeItem('token')
            message.error(`Please sign in again`)
            navigate('/login')
        }
    }

    useEffect(() => {
        checAccess();
    }, [])

    return (
        <div>
            <Flex className="navbar" justify="space-between" align="center" wrap gap="small">
                <Typography.Title level={4}>Admin panel</Typography.Title>
                <Space>
                    <Typography.Text>{email}</Typography.Text>
                    <Button onClick={logout}>Logout</Button>
                </Space>
            </Flex>

            <Card className="admin-panel">
                <Space className="panel-btns">
                    <Tooltip>
                        <Button icon={<LockOutlined />} disabled={loading || !toBlock.length}
                            onClick={() => changeStatus(toBlock, 2, 'Users blocked')}>
                            Block
                        </Button>
                    </Tooltip>
                    <Tooltip>
                        <Button icon={<UnlockOutlined />} disabled={loading}
                            onClick={() => changeStatus(toUnblock, 1, 'Users unblocked')}>
                            Unblock selected
                        </Button>
                    </Tooltip>
                    <Tooltip>
                        <Button danger icon={<DeleteFilled />} disabled={loading}
                            onClick={() => changeStatus(selectedUsers, 3, 'Users deleted')} >
                            Delete selected
                        </Button>
                    </Tooltip>
                    <Tooltip>
                        <Button danger icon={<FireFilled />} disabled={loading}
                            onClick={() => changeStatus(unverified, 3, 'Unverified users deleted')} >
                            Delete all unverified
                        </Button>
                    </Tooltip>
                </Space>

                <Table
                    rowKey="email"
                    columns={columns}
                    dataSource={users}
                    pagination={false}
                    loading={loading}
                    rowSelection={{ selectedRowKeys: selected, onChange: setSelected }}
                />
            </Card>
        </div>
    );
};

export default UsersPanel;
