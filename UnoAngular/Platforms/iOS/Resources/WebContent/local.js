//Setting the class name to apply styles to validate script execution
document.getElementById('testDiv').className = 'divi';

document.getElementById('testDiv').addEventListener('click', function() {
    alert('Div clicked!');
});

console.log('Script loaded successfully.');