import React from 'react';
import './PawBackground.css';

const PAWS = [
    { top: '5%',  left: '8%',  size: 36, rotate: -20 },
    { top: '12%', left: '73%', size: 24, rotate: 35  },
    { top: '18%', left: '45%', size: 44, rotate: 10  },
    { top: '25%', left: '22%', size: 28, rotate: -45 },
    { top: '30%', left: '88%', size: 38, rotate: 60  },
    { top: '38%', left: '60%', size: 22, rotate: -15 },
    { top: '42%', left: '5%',  size: 40, rotate: 80  },
    { top: '50%', left: '35%', size: 26, rotate: -30 },
    { top: '55%', left: '78%', size: 34, rotate: 20  },
    { top: '60%', left: '15%', size: 30, rotate: 55  },
    { top: '65%', left: '55%', size: 46, rotate: -10 },
    { top: '70%', left: '90%', size: 24, rotate: 40  },
    { top: '75%', left: '30%', size: 36, rotate: -60 },
    { top: '82%', left: '68%', size: 28, rotate: 25  },
    { top: '88%', left: '10%', size: 38, rotate: -35 },
    { top: '8%',  left: '52%', size: 30, rotate: -50 },
    { top: '33%', left: '40%', size: 22, rotate: -25 },
    { top: '78%', left: '48%', size: 34, rotate: 45  },
    { top: '20%', left: '62%', size: 32, rotate: -18 },
    { top: '92%', left: '82%', size: 22, rotate: 70  },
];

const PawBackground = () => (
    <div className="paw-bg">
        {PAWS.map((p, i) => (
            <img
                key={i}
                src="/paw-tile.png"
                alt=""
                className="paw-bg-icon"
                style={{
                    top: p.top,
                    left: p.left,
                    width: `${p.size}px`,
                    height: `${p.size}px`,
                    transform: `rotate(${p.rotate}deg)`,
                }}
            />
        ))}
    </div>
);

export default PawBackground;
