import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import "../../styles/components/movie/HeroSlider.scss";

const DEMO_SLIDES = [
    {
        id: 1,
        title: "Tiên Nghịch",
        description:
            "Vương Lâm từ một thiếu niên bình thường bước lên con đường nghịch thiên tu tiên đầy gian nan và thử thách.",
        badge: "4K",
        year: "2026",
        episode: "Tập 172/180",
        backdropUrl: "https://picsum.photos/1280/560?random=11",
    },
    {
        id: 2,
        title: "Mục Thần Ký",
        description:
            "Hành trình khám phá Đại Khư bí ẩn của Tần Mục và những truyền kỳ chấn động cửu châu.",
        badge: "SUB+TM",
        year: "2026",
        episode: "Tập 114",
        backdropUrl: "https://picsum.photos/1280/560?random=12",
    },
    {
        id: 4,
        title: "Quang Âm Chi Ngoại",
        description:
            "Giữa thế giới đổ nát và tàn khốc, Hứa Thanh từng bước sinh tồn và tìm kiếm ánh sáng giữa dòng chảy thời gian.",
        badge: "VIP",
        year: "2026",
        episode: "Tập 53/78",
        backdropUrl: "https://picsum.photos/1280/560?random=13",
    },
];

// Banner trình chiếu phim nổi bật ở đầu trang chủ
const HeroSlider = () => {
    const [activeIndex, setActiveIndex] = useState(0);

    useEffect(() => {
        const timer = setInterval(() => {
            setActiveIndex((prev) => (prev + 1) % DEMO_SLIDES.length);
        }, 5000);
        return () => clearInterval(timer);
    }, []);

    const currentSlide = DEMO_SLIDES[activeIndex];

    const handlePrev = () => {
        setActiveIndex((prev) => (prev - 1 + DEMO_SLIDES.length) % DEMO_SLIDES.length);
    };

    const handleNext = () => {
        setActiveIndex((prev) => (prev + 1) % DEMO_SLIDES.length);
    };

    return (
        <section className="hero-slider">
            <div className="hero-slide">
                <img
                    src={currentSlide.backdropUrl}
                    alt={currentSlide.title}
                    className="hero-backdrop"
                />

                <div className="hero-overlay">
                    <div className="hero-content">
                        <div className="hero-meta">
                            <span className="meta-badge">{currentSlide.badge}</span>
                            <span className="meta-badge secondary">{currentSlide.year}</span>
                            <span className="meta-badge secondary">{currentSlide.episode}</span>
                        </div>

                        <h1 className="hero-title">{currentSlide.title}</h1>
                        <p className="hero-desc">{currentSlide.description}</p>

                        <div className="hero-actions">
                            <Link to={`/watch/${currentSlide.id}`} className="btn-watch">
                                Xem ngay
                            </Link>
                            <Link to={`/movie/${currentSlide.id}`} className="btn-detail">
                                Chi tiết
                            </Link>
                        </div>
                    </div>
                </div>
            </div>

            <button type="button" className="hero-nav prev" onClick={handlePrev} aria-label="Slide trước">
                ‹
            </button>
            <button type="button" className="hero-nav next" onClick={handleNext} aria-label="Slide tiếp">
                ›
            </button>

            <div className="hero-dots">
                {DEMO_SLIDES.map((slide, index) => (
                    <button
                        key={slide.id}
                        type="button"
                        className={`dot ${index === activeIndex ? "active" : ""}`}
                        onClick={() => setActiveIndex(index)}
                        aria-label={`Chuyển đến ${slide.title}`}
                    />
                ))}
            </div>
        </section>
    );
};

export default HeroSlider;
