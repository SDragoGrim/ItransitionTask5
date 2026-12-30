import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Alert, Button, Form, Input, message, Flex, Card, Tabs } from 'antd';
import './Form.css';

const Register = ({ tab }) => {
    const navigate = useNavigate()
    const [loading, setLoading] = useState(false)
    const [confirmToken, setConfirmToken] = useState(null)
    const [form] = Form.useForm();

    const onFinish = async (values) => {
        try {
            const res = await fetch('/Register', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(values)
            })

            if (!res.ok) {
                message.error(await getErrorText(res));
                return
            }
            const data = await res.json()
            setConfirmToken(data.confirmToken)
            message.success('You are registered');
            form.resetFields()
        }
        catch (e) {
            console.log(e)
            message.error(e.message)
        }
    }

    const getErrorText = async (res) => {
        const text = await res.text()
        return text;
    }

    const onVerify = async () => {
        try {
            const res = await fetch('/Confirm?confirmToken=' + confirmToken, { method: 'POST' })
            if (!res.ok) {
                message.error(await getErrorText(res))
                return
            }
            message.success('E-mail is verified')
            setConfirmToken(null)
        }
        catch (e) {
            console.log(e)
            message.error(e.message)
        }
    }

    const items = [
        { key: 'login', label: 'Login', path: '/login' },
        { key: 'register', label: 'Register', key: '/register' },
    ]

    return (
        <Flex className="form-container" justify="center" align="center" >
            <Card className="form-card-body">
                <Tabs items={items} activeKey={tab} onChange={(key) => navigate('/' + key)} />

                <Form form={form} layout="vertical" onFinish={onFinish} >
                    <Form.Item name="surname" label="Surname" rules={[{ required: true, max: 20 }]}>
                        <Input />
                    </Form.Item>
                    <Form.Item name="name" label="Name" rules={[{ required: true, max: 20 }]}>
                        <Input />
                    </Form.Item>
                    <Form.Item name="middleName" label="Middle name" rules={[{ max: 20 }]}>
                        <Input />
                    </Form.Item>
                    <Form.Item name="email" label="E-mail" rules={[{ required: true, type: 'email' }]}>
                        <Input />
                    </Form.Item>

                    <Form.Item name="password" label="Password" rules={[{ required: true }]}>
                        <Input.Password />
                    </Form.Item>

                    <Button type="primary" htmlType="submit">Register</Button>
                    {confirmToken && (
                        <>
                            <Alert className="alert"
                                type="success"
                                title="You are registered and can log in"
                            ></Alert>
                            <Button type="link" onClick={async () => {
                                await onVerify();
                                navigate('/login')
                            }} > Click here to verify an e-mail</Button>
                        </>
                    )}
                </Form>
            </Card>
        </Flex>
    );
};
export default Register;