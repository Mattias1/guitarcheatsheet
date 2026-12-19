export function setHtml(selector, html) {
  document.querySelector(selector).innerHTML = html;
}

export function setChecked(selector, checked) {
  document.querySelector(selector).checked = checked;
}

export function setDisabled(selector, disabled) {
  document.querySelector(selector).disabled = disabled;
}

export function onControlChange(selector, handler) {
  document.querySelector(selector).addEventListener("change", event => {
    const input = event.target;
    const isCheckbox = input.type === "checkbox";
    handler(input.name, isCheckbox ? String(input.checked) : input.value);
  });
}
