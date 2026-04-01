<?php
$host="localhost";
$port=3306;
$socket="";
$user="root";
$password="admin";
$dbname="db_test";

$con = new mysqli($host, $user, $password, $dbname, $port, $socket)
	or die ('Could not connect to the database server' . mysqli_connect_error());
if ($con)
	print "연결성공";
?>
<HTML>
<HEAD>
</HEAD>
<BODY>
<H2> 고객 목록 </H2>	
<TABLE border=1>	
<THEAD>
<TR>
	<TH>고객아이디</TH>
	<TH>고객이름</TH>
	<TH>나이</TH>
	<TH>등급</TH>
	<TH>직업</TH>
	<TH>적립금</TH>
</TR>
</THEAD>
<TBODY>
<?php
$query = "SELECT * FROM db_test.고객";


if ($stmt = $con->prepare($query)) {
    $stmt->execute();
    $stmt->bind_result($id, $name, $age, $level,$job, $deposit);
    while ($stmt->fetch()) {
?>
	<TR>
        <TD><?php echo $id ?></TD>
		<TD><?php echo $name ?></TD>
		<TD><?php echo $age ?></TD>
		<TD><?php echo $level ?></TD>
		<TD><?php echo $job ?></TD>
		<TD><?php echo $deposit ?></TD>
	</TR>	
<?php
	}
    $stmt->close();
}

$con->close();
?>
</TBODY>
</BODY>
</HTML>