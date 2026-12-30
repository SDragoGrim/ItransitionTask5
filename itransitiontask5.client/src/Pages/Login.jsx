import React from 'react';
import './Form.css';
import { useNavigate } from 'react-router-dom';
import { Button, Form, Input, message, Flex, Card, Tabs } from 'antd';
import { UserOutlined, LockOutlined } from '@ant-design/icons';

const Login = ({ tab }) => {
    const navigate = useNavigate()
    const onFinish = async (values) => {
        try {
            const res = await fetch('/Login', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(values)
            })

            if (!res.ok) {
                message.error(await getErrorText(res))
                return;
            }

            const user = await res.json()
            localStorage.setItem('token', user.token);
            localStorage.setItem('email', user.email)
            navigate('/userPage')
        }
        catch (e) {
            console.log(e)
            message.error('Server error')
        }
    }

    const getErrorText = async (res) => {
        const text = await res.text()
        return text;
    }

    const items = [
        { key: 'login', label: 'Login', path: '/login' },
        { key: 'register', label: 'Register', key: '/register' },
    ]

    return (
        <Flex className="form-container" justify="center" align="center">
            <Card className="form-card-body">
                <Tabs items={items} activeKey={tab} onChange={(path) => navigate(path)} />
                <Form onFinish={onFinish} >
                    <Form.Item name="email" rules={[{ required: true, message: 'Enter e-mail' }]}>
                        <Input prefix={<UserOutlined />} placeholder="E-mail" />
                    </Form.Item>

                    <Form.Item name="password" rules={[{ required: true, message: "Enter password" }]}>
                        <Input.Password prefix={<LockOutlined />} placeholder="Password" />
                    </Form.Item>

                    <Button type="primary" htmlType="submit">Login</Button>
                </Form>

            </Card>
        </Flex>
    );
};
export default Login;