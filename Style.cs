body {
  margin: 0;
  font-family: 'Roboto', sans-serif;
  background: linear-gradient(135deg, #0f2027, #203a43, #2c5364);
  color: #fff;
}

.hero-container {
  text-align: center;
  padding: 100px 20px;
  overflow: hidden;
}

.hero-title {
  font-size: 3em;
  margin-bottom: 40px;
  font-weight: bold;
}

.iam-animation .line {
  font-size: 1.5em;
  margin: 10px 0;
  opacity: 0;
  transform: translateY(20px);
  transition: opacity 1s ease, transform 0.6s ease;
}

.skill-badges {
  margin-top: 30px;
  display: flex;
  flex-wrap: wrap;
  justify-content: center;
  gap: 15px;
}

.skill-badges span {
  background: rgba(255, 255, 255, 0.15);
  padding: 10px 15px;
  border-radius: 20px;
  font-size: 0.9em;
  opacity: 0;
  transform: translateY(20px);
  transition: opacity 0.6s ease, transform 0.6s ease;
}

.cta-button {
  display: inline-block;
  margin-top: 40px;
  padding: 15px 30px;
  font-size: 1.1em;
  background: #00bfff;
  color: #fff;
  text-decoration: none;
  border-radius: 30px;
  transition: background 0.3s ease, transform 0.3s ease;
}

.cta-button:hover {
  background: #009acd;
  transform: translateY(-3px);
}

@media (max-width: 768px) {
  .hero-title {
    font-size: 2em;
  }
  .iam-animation .line {
    font-size: 1.2em;
  }
  .skill-badges {
    flex-direction: column;
    gap: 10px;
  }
}
