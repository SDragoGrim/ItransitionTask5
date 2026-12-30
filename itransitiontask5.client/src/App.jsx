import React from 'react';

import { ConfigProvider } from 'antd';
import { Route, Routes, useLocation } from 'react-router-dom';
import UsersPanel from './Pages/UsersPanel';
import Login from './Pages/Login';
import Register from './Pages/Register';
import NotFound from './Pages/NotFound';


const App = () => {

    return (
        <ConfigProvider>
            <div className="main-div">
                <Routes>
                    <Route path="/userPage" element={<UsersPanel />} />
                    <Route path="/login" element={<Login tab="login" />} />
                    <Route path="/register" element={<Register tab="register" />} />
                    <Route path="/*" element={<NotFound tab="register" />} />
                </Routes>
            </div>
        </ConfigProvider>
    );
};

export default App;
