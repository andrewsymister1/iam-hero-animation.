document.addEventListener("DOMContentLoaded", () => {
  const lines = document.querySelectorAll(".iam-animation .line");
  const badges = document.querySelectorAll(".skill-badges span");

  let delay = 0;
  lines.forEach((line, idx) => {
    setTimeout(() => {
      line.style.opacity = 1;
      line.style.transform = "translateY(0)";
    }, delay);
    delay += 1500; // 1.5s between lines
  });

  // Animate skill badges after lines
  setTimeout(() => {
    badges.forEach((badge, idx) => {
      setTimeout(() => {
        badge.style.opacity = 1;
        badge.style.transform = "translateY(0)";
      }, idx * 500);
    });
  }, delay);
});
