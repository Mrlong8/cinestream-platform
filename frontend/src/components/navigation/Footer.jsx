import { Link } from "react-router-dom";
import "../../styles/components/navigation/Footer.scss";

// Hiển thị chân trang với thông tin thương hiệu, liên kết nhanh và bản quyền
const Footer = () => {
    return (
        <footer className="site-footer">
            <div className="footer-container">
                <div className="footer-brand">
                    <Link to="/" className="logo">
                        Cine<span>Stream</span>
                    </Link>
                    <p>Nền tảng xem phim trực tuyến và đặt vé rạp chiếu nhanh chóng.</p>
                </div>

                <div className="footer-links">
                    <h4>Khám phá</h4>
                    <Link to="/">Trang chủ</Link>
                    <Link to="/vip-plans">Gói hội viên VIP</Link>
                    <Link to="/showtimes">Lịch chiếu rạp</Link>
                </div>

                <div className="footer-links">
                    <h4>Hỗ trợ</h4>
                    <Link to="/login">Đăng nhập</Link>
                    <Link to="/register">Đăng ký</Link>
                </div>
            </div>

            <div className="footer-bottom">
                <p>© {new Date().getFullYear()} CineStream. All rights reserved.</p>
            </div>
        </footer>
    );
};

export default Footer;