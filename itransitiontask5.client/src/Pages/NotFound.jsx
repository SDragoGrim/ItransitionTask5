import { useNavigate } from 'react-router-dom';
import { Alert, Button, Flex, Card } from 'antd';
import './Form.css';

function NotFound() {
    const navigate = useNavigate()
    return (
        <Flex className="form-container" justify="center" align="center">
            <Card>
                <Alert
                    type="danger"
                    title="Page not found, please log in!"
                ></Alert>
                <Button className="btn" onClick={(key) => navigate('/login')}>
                    Login
                </Button>

            </Card>
        </Flex>
    );
}

export default NotFound;