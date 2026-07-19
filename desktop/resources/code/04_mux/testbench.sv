module tb;
  logic [7:0] a,b,y;
  logic sel;
  mux2 #(.WIDTH(8)) u(a,b,sel,y);
  initial begin
    $dumpfile("wave.vcd");
    $dumpvars(0, tb);
    a=8'h35; b=8'hCA; sel=0; #1;
    if(y!==a) $fatal(1, "sel0");
    sel=1; #1;
    if(y!==b) $fatal(1, "sel1");
    $display("SVSPRINT_PASS mux");
    $finish;
  end
endmodule
