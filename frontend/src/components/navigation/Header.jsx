import { Link, NavLink } from "react-router-dom";
import "../../styles/components/navigation/Header.scss";

// Hiển thị thanh điều hướng trên cùng với logo, menu chính và nút đăng nhập
const Header = () => {
    return (
        <header className="site-header">
            <div className="header-container">
                <Link to="/" className="logo">
                    Cine<span>Stream</span>
                </Link>

                <nav className="nav-links">
                    <NavLink to="/" end>
                        Trang chủ
                    </NavLink>
                    <NavLink to="/showtimes">
                        Lịch chiếu
                    </NavLink>
                    <NavLink to="/vip-plans">
                        Gói VIP
                    </NavLink>
                </nav>

                <div className="header-actions">
                    <Link to="/login" className="btn-login">
                        Đăng nhập
                    </Link>
                </div>
            </div>
        </header>
    );
};

export default Header;